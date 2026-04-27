using Microsoft.EntityFrameworkCore;
using Chatbot.Data.Models;

namespace Chatbot.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Faq> Faqs { get; set; }
        public DbSet<ChatLog> ChatLogs { get; set; }
    }
}
