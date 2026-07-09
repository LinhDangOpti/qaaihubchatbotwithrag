using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using EPiServer;
using EPiServer.Authorization;
using EPiServer.Core;
using EPiServer.Forms.EditView.Models.Internal;
using EPiServer.Forms.Implementation.Elements;
using EPiServer.Security;
using Ericsson.Website.Plugins.SelectionElementBlockSorting.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ericsson.Website.Plugins.SelectionElementBlockSorting
{
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins")]
    [Route("[controller]")]
    public class SelectionElementBlockSortingController : Controller
    {
        private readonly IContentRepository _contentRepository;

        public SelectionElementBlockSortingController(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        [Route("[action]")]
        public ActionResult Index()
        {
            return View("~/Plugins/SelectionElementBlockSorting/Views/Index.cshtml");
        }

        [Route("[action]")]
        [HttpPost]
        public JsonResult Order(BlockSortingModel model)
        {
            var selectionBlock = (SelectionElementBlock)_contentRepository.Get<SelectionElementBlock>(new ContentReference(model.Id)).CreateWritableClone();

            if (selectionBlock != null)
            {
                var oldOrderedItems = selectionBlock.Items;

                IEnumerable<OptionItem> newOrderedItems = null;

                if (model.Order.Equals("asc", StringComparison.OrdinalIgnoreCase))
                {
                    newOrderedItems = string.IsNullOrEmpty(model.Culture) ?
                            selectionBlock.Items.OrderBy(i => i.Caption) :
                            selectionBlock.Items.OrderBy(i => i.Caption, StringComparer.Create(new CultureInfo(model.Culture), false));

                    selectionBlock.Items = newOrderedItems;
                }
                else if (model.Order.Equals("desc", StringComparison.OrdinalIgnoreCase))
                {
                    newOrderedItems = string.IsNullOrEmpty(model.Culture) ?
                        selectionBlock.Items.OrderByDescending(i => i.Caption) :
                        selectionBlock.Items.OrderByDescending(i => i.Caption, StringComparer.Create(new CultureInfo(model.Culture), false));

                    selectionBlock.Items = newOrderedItems;

                }

                _contentRepository.Publish(selectionBlock.Content, AccessLevel.NoAccess);

                SortingResultModel resultModel = new SortingResultModel
                {
                    OldList = oldOrderedItems,
                    NewList = newOrderedItems
                };

                return Json(resultModel);
            }

            return Json("no data found");
        }
    }
}