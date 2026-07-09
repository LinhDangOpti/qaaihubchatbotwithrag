using EPiServer.ServiceLocation;
using Ericsson.Configuration;
using Ericsson.Core.WebApi.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Ericsson.Core.Business;

namespace Ericsson.Core.Helpers
{
    /// <summary>
    /// Common helper methods for Business portal API
    /// </summary>
    public class BusinessPortalApiHelper
    {
        private static readonly EbusinessConfiguration EbusinessConfiguration = ServiceLocator.Current.GetService<EbusinessConfiguration>();
        private static readonly byte[] EncryptionIVa = new byte[] { 0x0b, 0x0c, 0x0d, 0x0e, 0x0f, 0x11, 0x11, 0x12, 0x13, 0x14, 0x0e, 0x16, 0x17 };

        public static ApiConfiguration GetApiConfiguration(ApiServices apiServiceType)
        {
            var config = new ApiConfiguration
            {
                TokenCacheKey = Global.TokenCacheKeys.EBusiness,
                ApiService = apiServiceType.ToString(),
                ClientSecret = EbusinessConfiguration.ClientSecret,
                ClientId = EbusinessConfiguration.ClientId,
                ApiKey = EbusinessConfiguration.TokenUrl
            };
            switch (apiServiceType)
            {
                case ApiServices.NotificationsFeed:
                    config.BaseAddress = EbusinessConfiguration.NotificationsFeed;
                    break;
                case ApiServices.CommunitiesFeed:
                    config.BaseAddress = EbusinessConfiguration.CommnunitiesFeed;
                    break;
                case ApiServices.FeaturedContentsFeed:
                    config.BaseAddress = EbusinessConfiguration.FeaturedContentsFeed;
                    break;
                case ApiServices.ApplicationListFeed:
                    config.BaseAddress = EbusinessConfiguration.ApplicationListFeed;
                    break;
                case ApiServices.AllApplicationListFeed:
                    config.BaseAddress = EbusinessConfiguration.AllApplicationListFeed;
                    break;
                case ApiServices.CustomerServiceRequestFeed:
                    config.TokenCacheKey = Global.TokenCacheKeys.CSR;
                    config.ClientId = EbusinessConfiguration.CSRClientId;
                    config.ClientSecret = EbusinessConfiguration.CSRClientSecret;
                    config.BaseAddress = EbusinessConfiguration.CustomerServiceRequestFeed;
                    break;
                case ApiServices.UserProfile:
                    config.BaseAddress = EbusinessConfiguration.UserProfile;
                    config.Allow404 = true;
                    break;
                case ApiServices.EcdUserProfile:
                    config.BaseAddress = EbusinessConfiguration.EcdUserProfile;
                    break;
                case ApiServices.UpdateEcdNopId:
                    config.BaseAddress = EbusinessConfiguration.EcdUpdateNopId;
                    break;
                case ApiServices.UpdateEcdCountryCompany:
                    config.BaseAddress = EbusinessConfiguration.EcdUpdateCountryCompany;
                    break;
                case ApiServices.ReadNotifications:
                    config.BaseAddress = EbusinessConfiguration.ReadNotifications;
                    break;
                case ApiServices.ExtranetSitesDocInfo:
                    config.RequestUri = EbusinessConfiguration.ExtranetSitesDocInfo;
                    break;
                case ApiServices.InsertChatbotLog:
                    config.RequestUri = EbusinessConfiguration.InsertChatbotLog;
                    break;
                case ApiServices.AllApplications:
                    config.BaseAddress = EbusinessConfiguration.AllApplications;
                    break;
                case ApiServices.ReadCommunitiesFeed:
                    config.BaseAddress = EbusinessConfiguration.ReadCommunitiesFeed;
                    break;
                case ApiServices.UserProfileFromIdm:
                    config.Allow404 = true;
                    break;
                default:
                    config.BaseAddress = string.Empty;
                    break;
            }

            return config;
        }

        /// <summary>
        /// Encrypt plain text data
        /// </summary>
        /// <param name="text">data need to be encrypted</param>
        /// <param name="salt">A random string of characters that you append or prepend to the password before hashing it</param>
        /// <returns></returns>
        public static string Encrypt(string text, string salt)
        {
            try
            {
                using (Aes aes = Aes.Create())
                {
                    Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(Encoding.UTF8.GetString(EncryptionIVa, 0, EncryptionIVa.Length), Encoding.UTF8.GetBytes(salt));
                    aes.Key = deriveBytes.GetBytes(128 / 8);
                    aes.IV = aes.Key;
                    using (MemoryStream encryptionStream = new MemoryStream())
                    {
                        using (CryptoStream encrypt = new CryptoStream(encryptionStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            byte[] cleanText = Encoding.UTF8.GetBytes(text);
                            encrypt.Write(cleanText, 0, cleanText.Length);
                            encrypt.FlushFinalBlock();
                        }

                        byte[] encryptedData = encryptionStream.ToArray();
                        string encryptedText = Convert.ToBase64String(encryptedData);


                        return encryptedText;
                    }
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Call Encrypt method internally, just add a step to replace '/' with ' '.
        /// </summary>
        /// <param name="text"></param>
        /// <param name="salt"></param>
        /// <returns></returns>
        public static string EncryptForUri(string text, string salt)
        {
            return Encrypt(text, salt).Replace('/', ' ');
        }

        public static async Task<string> DecryptAsync(string encryptedBase64, string salt)
        {
            if (string.IsNullOrEmpty(encryptedBase64))
            {
                return string.Empty;
            }

            try
            {
                encryptedBase64 = encryptedBase64.Replace(' ', '/');
                byte[] encryptedData = Convert.FromBase64String(encryptedBase64);
                using (Aes aes = Aes.Create())
                {
                    Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(
                        Encoding.UTF8.GetString(EncryptionIVa, 0, EncryptionIVa.Length),
                        Encoding.UTF8.GetBytes(salt));
                    byte[] key = deriveBytes.GetBytes(128 / 8);
                    using (MemoryStream mStream = new MemoryStream(encryptedData))
                    {
                        using (CryptoStream cryptoStream = new CryptoStream(
                            mStream,
                            aes.CreateDecryptor(key, key),
                            CryptoStreamMode.Read))
                        {
                            using (StreamReader decryptReader = new StreamReader(cryptoStream))
                            {
                                string decryptedMessage = await decryptReader.ReadToEndAsync();
                                return decryptedMessage;
                            }
                        }

                    }
                }
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}