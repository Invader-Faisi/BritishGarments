using DinkToPdf;
using DinkToPdf.Contracts;

public class PdfReportService
{
    private readonly IConverter _converter;

    public PdfReportService(IConverter converter)
    {
        _converter = converter;
    }

    public byte[] GeneratePdfReport(string htmlContent)
    {
        var doc = new HtmlToPdfDocument()
        {
            GlobalSettings = {
                PaperSize = PaperKind.A4,
                Orientation = Orientation.Portrait
            },
            Objects = {
                new ObjectSettings() {
                    PagesCount = true,
                    HtmlContent = htmlContent,
                    WebSettings = { DefaultEncoding = "utf-8" }
                }
            }
        };

        return _converter.Convert(doc);
    }
}
