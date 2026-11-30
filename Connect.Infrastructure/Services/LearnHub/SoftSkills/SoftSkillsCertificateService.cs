using Connect.Application.Interfaces.Services.LearnHub.SoftSkills;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System.Globalization;

namespace Connect.Infrastructure.Services.LearnHub.SoftSkills
{
    public sealed class SoftSkillsCertificateService : ISoftSkillsCertificateService
    {
        private readonly string _templatePath;
        private readonly ILogger<SoftSkillsCertificateService> _logger;

        public SoftSkillsCertificateService(IHostEnvironment environment,
            ILogger<SoftSkillsCertificateService> logger)
        {
            _logger = logger;

            _templatePath = Path.Combine(
                environment.ContentRootPath,
                "Assets",
                "Certificates",
                "StatesPronunciationCertificateTemplate.pdf");
        }

        public byte[] Generate(
            string employeeName,
            DateTime completionDate)
        {
            if (string.IsNullOrWhiteSpace(employeeName))
            {
                throw new ArgumentException(
                    "Employee name is required.",
                    nameof(employeeName));
            }

            if (!File.Exists(_templatePath))
            {
                _logger.LogError(
                    "Certificate template not found at {TemplatePath}",
                    _templatePath);

                throw new FileNotFoundException(
                    "Certificate template was not found.",
                    _templatePath);
            }

            using var input = File.OpenRead(_templatePath);

            using var document = PdfReader.Open(
                input,
                PdfDocumentOpenMode.Modify);

            if (document.PageCount != 1)
            {
                throw new InvalidOperationException(
                    "Certificate template must contain exactly one page.");
            }

            var page = document.Pages[0];

            using (var graphics = XGraphics.FromPdfPage(
                page,
                XGraphicsPdfPageOptions.Append))
            {
                DrawEmployeeName(
                    graphics,
                    page,
                    employeeName.Trim());

                DrawCompletionDate(
                    graphics,
                    page,
                    completionDate);
            }

            using var output = new MemoryStream();

            document.Save(output, false);

            _logger.LogInformation(
                "Soft Skills certificate PDF generated successfully.");

            return output.ToArray();
        }

        private static void DrawEmployeeName(
            XGraphics graphics,
            PdfPage page,
            string employeeName)
        {
            const double left = 252;
            const double right = 690;
            const double minimumFontSize = 13;

            double fontSize = 20;

            XFont font = new(
                "Certificate",
                fontSize,
                XFontStyleEx.Bold);

            double textWidth = graphics.MeasureString(
                employeeName,
                font).Width;

            // Reduce font size for long employee names.
            while (
                textWidth > right - left - 12 &&
                fontSize > minimumFontSize)
            {
                fontSize--;

                font = new XFont(
                    "Certificate",
                    fontSize,
                    XFontStyleEx.Bold);

                textWidth = graphics.MeasureString(
                    employeeName,
                    font).Width;
            }

            if (textWidth > right - left - 12)
            {
                throw new ArgumentException(
                    "Employee name is too long for the certificate.");
            }

            double x = left +
                (right - left - textWidth) / 2;

            // Original pdf-lib Y = 365 (from bottom).
            // PDFsharp Y starts from the top.
            double y = page.Height.Point - 365;

            var brush = new XSolidBrush(
                XColor.FromArgb(5, 74, 102));

            graphics.DrawString(
                employeeName,
                font,
                brush,
                new XPoint(x, y));
        }

        private static void DrawCompletionDate(
            XGraphics graphics,
            PdfPage page,
            DateTime completionDate)
        {
            var font = new XFont(
                "Certificate",
                10,
                XFontStyleEx.Regular);

            string formattedDate = completionDate.ToString(
                "dd MMMM yyyy",
                CultureInfo.InvariantCulture);

            double x = 44;

            // Original pdf-lib Y = 33 (from bottom).
            double y = page.Height.Point - 33;

            graphics.DrawString(
                $"Date: {formattedDate}",
                font,
                XBrushes.White,
                new XPoint(x, y));
        }
    }
}
