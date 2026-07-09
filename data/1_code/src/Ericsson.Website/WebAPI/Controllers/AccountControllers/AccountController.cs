#nullable enable
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.RedisCache;
using Ericsson.Core.Services.Interfaces;
using Ericsson.Core.Services.Interfaces.IBusinessPortalFeedServices;
using Ericsson.Core.Services.Interfaces.Logging;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Website.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ericsson.Website.WebApi.Controllers.AccountControllers
{
    /// <summary>
    /// API controller for access / update user's data stored in Redis
    /// </summary>
    /// <seealso cref="BaseApiController" />
    [Authorize(Roles = "Authenticated")]
    [Route("api/account")]
    public class AccountController : BaseApiController
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IWebsiteLogger _websiteLogger;
        private readonly IBusinessPortalFeedService _businessPortalFeedService;

        public AccountController(ICustomerRepository customerRepository, IWebsiteLogger websiteLogger, IBusinessPortalFeedService businessPortalFeedService)
        {
            _customerRepository = customerRepository;
            _websiteLogger = websiteLogger;
            _businessPortalFeedService = businessPortalFeedService;
        }

        #region APIs

        [Route("getAccountInfo")]
        [HttpGet]
        public async Task<object> GetAccountInfo()
        {
            // Retrieve user name
            var userName = User!.Identity!.Name!.ToLower();
            var result = new PortalDataApiModel<object>
            {
                Result = false
            };

            try
            {
                var accountInfo = await _customerRepository.GetCustomerInfoAsync(userName);

                if (accountInfo != null)
                {
                    result.Data = accountInfo;
                }

                result.Result = true;
            }
            catch (Exception e)
            {
                result.ErrorMessage = e.InnerException != null ? $"{e.Message}: {e.InnerException.Message}" : e.Message;
                _websiteLogger.Error(e, $"GetAccountInfo error {e.Message}");
            }

            return result;
        }

        [Route("setAccountInfo")]
        [HttpPost]
        public async Task<object> SetAccountInfo([FromForm] SetAccountInfoRequestModel model)
        {
            var result = new PortalDataApiModel<object>
            {
                Result = false
            };

            try
            {
                string userSignum = User.Identity.ToClaimsIdentity().GetSignum();
                List<UserPortalProfile> accounts = await _businessPortalFeedService.GetUserPortalProfilesAsync(userSignum);
                UserPortalProfile? targetPortalAccount = accounts.FirstOrDefault(x => x.AccountId == model.AccountId);
                if (targetPortalAccount == null)
                {
                    result.ErrorMessage = $"Current signum '{userSignum}' does not have access to account id: '{model.AccountId}'.";
                    return result;
                }

                string nopId = targetPortalAccount.LoginId;

                Customer? customer = null;
                string userName = User!.Identity!.Name!.ToLower();
                var existingCustomer = await _customerRepository.GetCustomerInfoAsync(userName);
                if (existingCustomer != null)
                {
                    customer = existingCustomer;
                    customer.CustomerProfile.AccountId = model.AccountId.ToString();

                    if (!string.IsNullOrEmpty(nopId))
                    {
                        customer.CustomerProfile.NOPId = nopId;
                    }

                    customer.CustomerProfile.LastModifiedBy = LastModifiedBy.Dotcom;
                    customer.CustomerProfile.TimeSpan = DateTime.Now;
                }
                else
                {
                    customer = new Customer
                    {
                        Signum = userName,
                        Browser = Request.Headers[HeaderNames.UserAgent],
                        CustomerProfile = new CustomerProfile(targetPortalAccount.AccountId.ToString(),
                                                              nopId,
                                                              string.Empty,
                                                              LastModifiedBy.Dotcom,
                                                              DateTime.Now)
                    };
                }
                await _customerRepository.SetCustomerInfoAsync(userName, customer, TimeSpan.FromHours(36));
                HttpContext.Session.SetCurrentPortalAccount(targetPortalAccount.AccountId,
                                                            targetPortalAccount.Account,
                                                            targetPortalAccount.ProductManuals,
                                                            targetPortalAccount.IsSupplier,
                                                            targetPortalAccount.IsPartner);

                result.Result = true;
                result.Data = true;
            }
            catch (Exception e)
            {
                result.ErrorMessage = e.InnerException != null ? $"{e.Message}: {e.InnerException.Message}" : e.Message;
                _websiteLogger.Error(e, $"setAccountInfo error {e.Message}");
            }

            return result;
        }

        [Route("setMarketInfo")]
        [HttpPost]
        public async Task<object> SetMarketInfo([FromForm] string marketId)
        {
            var result = new PortalDataApiModel<object>
            {
                Result = false
            };

            try
            {
                var userName = User!.Identity!.Name!.ToLower();
                Customer customer;
                var existingCustomer = await _customerRepository.GetCustomerInfoAsync(userName);
                if (existingCustomer != null)
                {
                    customer = existingCustomer;
                    if (!string.IsNullOrEmpty(marketId))
                    {
                        customer.CustomerProfile.MarketId = marketId;
                    }
                    customer.CustomerProfile.LastModifiedBy = LastModifiedBy.Dotcom;
                    customer.CustomerProfile.TimeSpan = DateTime.Now;
                }
                else
                {
                    customer = new Customer
                    {
                        Signum = userName,
                        Browser = Request.Headers[HeaderNames.UserAgent],
                        CustomerProfile = new CustomerProfile(string.Empty, null, marketId, LastModifiedBy.Dotcom, DateTime.Now)
                    };
                }

                await _customerRepository.SetCustomerInfoAsync(userName, customer, TimeSpan.FromHours(36));

                result.Result = true;
                result.Data = true;
            }
            catch (Exception e)
            {
                result.ErrorMessage = e.InnerException != null ? $"{e.Message}: {e.InnerException.Message}" : e.Message;
                _websiteLogger.Error(e, $"setMarketInfo error {e.Message}");
            }

            return result;
        }

        [Route("set-has-submitted-hidden-email-form")]
        [HttpPost]
        public void SetHasSubmittedHiddenEmailForm()
        {
            HttpContext.Session
                .SetHasSubmittedHiddenEmailForm(true);
        }
        #endregion


    }
}