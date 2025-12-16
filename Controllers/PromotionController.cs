using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealingShelter.Data;
using HealingShelter.Models;
using HealingShelter.ViewModels; // Don't forget this!

namespace HealingShelter.Controllers
{
    public class PromotionController : Controller
    {
        private readonly HsDbContext _context;

        public PromotionController(HsDbContext context)
        {
            _context = context;
        }

        // GET: /Promotion/Promotion
        public async Task<IActionResult> Promotion()
        {
            // 1. Fetch Promotions & Events
            var promotions = await _context.Promotions
                .OrderByDescending(p => p.EventDate)
                .ToListAsync();

            // 2. Fetch New Arrival Books (Latest 4 added to DB)
            var newBooks = await _context.Books
                .OrderByDescending(b => b.Id) // Higher ID = Newer
                .Take(4) // Show only 4 items
                .ToListAsync();

            // 3. Pack them into the ViewModel
            var viewModel = new PromotionViewModel
            {
                Promotions = promotions,
                NewArrivalBooks = newBooks
            };

            return View(viewModel);
        }

        // (Keep the Detail action as is, it doesn't need changing)
        public async Task<IActionResult> Detail(int id)
        {
            if (id == 0) return NotFound();
            var item = await _context.Promotions.FindAsync(id);
            if (item == null) return NotFound();

            return View(item);
        }
    }
}