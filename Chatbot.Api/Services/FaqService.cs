using Chatbot.Data;
using Chatbot.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Chatbot.Api.Services
{
    public class FaqService
    {
        private readonly AppDbContext _context;

        public FaqService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Faq?> SearchFaqAsync(string message)
        {
            return await _context.Faqs
                .FirstOrDefaultAsync(f => message.ToLower().Contains(f.Question.ToLower()));
        }
    }
}
