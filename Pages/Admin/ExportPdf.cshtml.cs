using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GrapeCity.Documents.Pdf;
using GrapeCity.Documents.Text;
using GrapeCity.Documents.Drawing;
using System.Drawing;
using WebApplication2.Pages.BusinessService;
using Microsoft.AspNetCore.Authorization;
 
namespace WebApplication2.Pages.Admin
{
 
    [Authorize(Roles = "Admin")]
    public class ExportPdfModel : PageModel
    {
        private readonly IDashboardService _dashboardService;
 
        public ExportPdfModel(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }
 
        public string? PreviewUrl { get; set; }
 
        // Xuất file tải về
        public async Task<IActionResult> OnGetExportAsync()
        {
            var pdfBytes = await GenerateReportPdfAsync();
            return File(pdfBytes, "application/pdf", $"Report_{DateTime.Now:yyyyMMddHHmm}.pdf");
        }
 
        // Xem trước PDF
        public async Task<IActionResult> OnGetPreviewAsync()
        {
            var pdfBytes = await GenerateReportPdfAsync();
            var base64 = Convert.ToBase64String(pdfBytes);
            PreviewUrl = $"data:application/pdf;base64,{base64}";
            return Page();
        }
 
        private async Task<byte[]> GenerateReportPdfAsync()
        {
            var (users, plants, reviews, messages) = await _dashboardService.GetAllForReportAsync();
 
            var doc = new GcPdfDocument();
            var page = doc.NewPage();
            var g = page.Graphics;
 
            // Load font Arial từ hệ thống (Windows)
            var font = GrapeCity.Documents.Text.Font.FromFile(@"C:\Windows\Fonts\arial.ttf");
 
            var tf = new TextFormat()
            {
                Font = font,
                FontSize = 14,
                ForeColor = Color.Black
            };
 
            float y = 50;
            g.DrawString("BÁO CÁO TỔNG HỢP", tf, new PointF(50, y));
            y += 30;
 
            tf.FontSize = 12;
            g.DrawString($"Số lượng user: {users.Count}", tf, new PointF(50, y)); y += 20;
            g.DrawString($"Số lượng cây: {plants.Count}", tf, new PointF(50, y)); y += 20;
            g.DrawString($"Số lượng review: {reviews.Count}", tf, new PointF(50, y)); y += 20;
            g.DrawString($"Số lượng tin nhắn: {messages.Count}", tf, new PointF(50, y));
 
            using var ms = new MemoryStream();
            doc.Save(ms);
            return ms.ToArray();
        }
 
    }
}