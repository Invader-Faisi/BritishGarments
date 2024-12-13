using BritishGarments.DataContext;
using BritishGarments.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace BritishGarments.Controllers
{
    public class ReportController : Controller
    {
        private readonly PdfReportService _pdfReportService;
        private readonly DBContext db;
        private readonly ICompositeViewEngine _viewEngine;
        private readonly ITempDataProvider _tempDataProvider;

        public ReportController(PdfReportService pdfReportService, DBContext context, ICompositeViewEngine viewEngine, ITempDataProvider tempDataProvider)
        {
            _pdfReportService = pdfReportService;
            db = context;
            _viewEngine = viewEngine;
            _tempDataProvider = tempDataProvider;
        }

        [HttpGet]
        public IActionResult StockReport()
        {
            var stock = db.Stocks.Include(x => x.Product).ThenInclude(p => p.Category).OrderByDescending(x => x.ProductId).ToList();
            return View(stock);
        }

        [HttpPost]
        public IActionResult GenerateStockReport()
        {
            // Retrieve stock data here
            var stock = db.Stocks.Include(x => x.Product).ThenInclude(p => p.Category).OrderByDescending(x => x.ProductId).ToList();

            // Generate the HTML content using the retrieved stock data
            var htmlContent = RenderViewToString(this, "StockReport", stock);

            // Generate PDF from HTML content
            var pdf = _pdfReportService.GeneratePdfReport(htmlContent);

            // Return PDF as file
            return File(pdf, "application/pdf", "StockReport.pdf");
        }

        private string RenderViewToString(Controller controller, string viewName, object model)
        {
            var viewData = new ViewDataDictionary(new Microsoft.AspNetCore.Mvc.ModelBinding.EmptyModelMetadataProvider(), new Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary())
            {
                Model = model
            };

            var tempData = new TempDataDictionary(controller.HttpContext, _tempDataProvider);

            using (var sw = new StringWriter())
            {
                var viewResult = _viewEngine.FindView(controller.ControllerContext, viewName, false);
                if (viewResult.View == null)
                {
                    throw new ArgumentNullException($"View '{viewName}' not found.");
                }

                var viewContext = new ViewContext(
                    controller.ControllerContext,
                    viewResult.View,
                    viewData,
                    tempData,
                    sw,
                    new Microsoft.AspNetCore.Mvc.ViewFeatures.HtmlHelperOptions()
                );

                viewResult.View.RenderAsync(viewContext).Wait();
                return sw.GetStringBuilder().ToString();
            }
        }
    }



}
