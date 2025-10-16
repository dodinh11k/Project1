using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Data;
using Microsoft.EntityFrameworkCore;

using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace WebApplication2.Pages.Admin
{
    [Authorize]
    public class NotificationModel : PageModel
    {
        private readonly AppDbContext _context;

        public NotificationModel(AppDbContext context)
        {
            _context = context;
        }

        public List<NotificationItem> Items { get; set; } = new List<NotificationItem>();

        public async Task OnGet()
        {
            // Lấy lịch sử thông báo từ hai nguồn: Messages và Plantreviews
            var messagesQ = _context.Messages
                .Include(m => m.Sender)
                .OrderByDescending(m => m.Createdat)
                .Select(m => new NotificationItem
                {
                    CreatedAt = m.Createdat ?? DateTime.MinValue,
                    HtmlContent = "<i class=\"bi bi-chat-dots\"></i> Tin nhắn từ <b>"
                                 + (m.Sender != null ? m.Sender.Username : ("User " + m.Senderid))
                                 + "</b>: " + (m.Content ?? string.Empty),
                    Type = "message"
                })
                .Take(50);

            var reviewsQ = _context.Plantreviews
                .OrderByDescending(r => r.Createdat)
                .Select(r => new NotificationItem
                {
                    CreatedAt = r.Createdat ?? DateTime.MinValue,
                    HtmlContent = "<i class=\"bi bi-star\"></i> Đánh giá mới: <b>" + (r.Rating ?? 0) + "⭐</b> - " + (r.Comment ?? string.Empty),
                    Type = "review"
                })
                .Take(50);

            Items = await messagesQ.Concat(reviewsQ)
                .OrderByDescending(x => x.CreatedAt)
                .Take(100)
                .ToListAsync();
        }
    }

    public class NotificationItem
    {
        public DateTime CreatedAt { get; set; }
        public string HtmlContent { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
    }
}


