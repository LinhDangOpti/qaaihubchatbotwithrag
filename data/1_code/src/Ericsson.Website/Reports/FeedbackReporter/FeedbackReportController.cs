using EPiServer;
using EPiServer.Core;
using EPiServer.Framework.Localization;
using Ericsson.Core.Helpers;
using Ericsson.Core.Models.Pages;
using Ericsson.Core.Services.Interfaces.Configuration;
using Ericsson.Core.Services.Interfaces.Repository;
using Ericsson.Website.Reports.FeedbackReporter.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using System.Globalization;
using System.Linq;

namespace Ericsson.Website.Reports.FeedbackReporter
{
    [Authorize(Roles = "Administrators, WebAdmins, CmsAdmins, agency-hub-web, Agency-Hub-Web")]
    [Route("[controller]")]
    public class FeedbackReportController : Controller
    {
        private readonly IFeedbackRepository _feedbackRepository;
        private readonly ISettingRepository _settingRepository;
        private readonly IContentRepository _contentRepository;
        public FeedbackReportController(IFeedbackRepository feedbackRepository, ISettingRepository settingRepository, IContentRepository contentRepository)
        {
            _feedbackRepository = feedbackRepository;
            _settingRepository = settingRepository;
            _contentRepository = contentRepository;
        }
        [Route("[action]")]
        public ActionResult Index(int? pageSize, int? page)
        {
            var currentPage = page ?? 1;
            var currentPageSize = pageSize ?? 20;
            var entityFeedbackReports = _feedbackRepository.GetAllFeedBack(currentPageSize, currentPage - 1, out var totalRecords);
            var viewModel = new FeedbackViewModel(totalRecords, entityFeedbackReports)
            {
                PageSize = currentPageSize,
                Page = currentPage
            };
            return View("~/Reports/FeedbackReporter/Views/Index.cshtml", viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("[action]")]
        public ActionResult Delete(string selectedItemId)
        {
            _feedbackRepository.DeleteFeedbackAsync(long.Parse(selectedItemId)).GetAwaiter().GetResult();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("[action]")]
        public ActionResult DeleteAll()
        {
            _feedbackRepository.DeleteAllFeedbacksAsync().GetAwaiter().GetResult();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("[action]")]
        public ActionResult Index()
        {
            var settingsPage = _settingRepository.SiteSettings;
            var message = ExportFeedbacks(settingsPage, DateTime.Now.ToString(CultureInfo.CurrentCulture));

            if (string.IsNullOrEmpty(message))
                ViewBag.InvalidContainer = LocalizationService.Current.GetString("/reports/feedbackreport/messages/invalidcontainer");
            else
                ViewBag.Message = message;

            var viewModel = GetFeedbacksDefault();

            return View("~/Reports/FeedbackReporter/Views/Index.cshtml", viewModel);
        }

        private DataTable GenerateFeedback()
        {
            // Prepare Data table for Excel export
            var exportTable = new DataTable("Feedback Report");

            // Prepare Column
            exportTable.Columns.Add("Email");
            exportTable.Columns.Add("Rate");
            exportTable.Columns.Add("Feedback");
            exportTable.Columns.Add("Url");
            exportTable.Columns.Add("Created date");

            var feedbacks = _feedbackRepository.GetAllFeedbacksForReport();
            foreach (var row in feedbacks.Select(item => new object[] { item.UserMail, item.Rate, item.Feedback, item.Url, item.CreatedDate }))
            {
                exportTable.Rows.Add(row);
            }

            return exportTable;
        }

        public string ExportFeedbacks(SiteSettingsPage settingsPage, string timestamp)
        {
            if (settingsPage == null || ContentReference.IsNullOrEmpty(settingsPage.FeedbacksReportContainer)) return null;
            var dataTable = GenerateFeedback();
            using var excelStream = ExcelHelper.ExportDataTable(dataTable);

            MediaHelpers.SaveOfficeFile(excelStream, ".xlsx",
                $"Feedbacks_report_{timestamp}",
                $"Feedbacks_report_{timestamp}", settingsPage.FeedbacksReportContainer);

            _contentRepository.TryGet(settingsPage.FeedbacksReportContainer, out ContentFolder contentFolder);
            var fileName = $"Feedbacks_report_{timestamp}.xlsx";
            var message = string.Format(LocalizationService.Current.GetString("/reports/feedbackreport/messages/generating"), contentFolder.Name, fileName);

            return message;
        }

        private FeedbackViewModel GetFeedbacksDefault()
        {
            var currentPage = 1;
            var currentPageSize = 20;
            var entityFeedbackReports = _feedbackRepository.GetAllFeedBack(currentPageSize, currentPage - 1, out var totalRecords);
            var viewModel = new FeedbackViewModel(totalRecords, entityFeedbackReports)
            {
                PageSize = currentPageSize,
                Page = currentPage
            };
            return viewModel;
        }

    }
}