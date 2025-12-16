using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HealingShelter.Data;
using HealingShelter.Models;
using Microsoft.EntityFrameworkCore;

namespace HealingShelter.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly HsDbContext _context;

        public AdminController(HsDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        // 1. LIST ALL BOOKS
        public async Task<IActionResult> BookManagement()
        {
            var books = await _context.Books.ToListAsync();
            return View(books);
        }

        // 2. CREATE BOOK (GET Page)
        public IActionResult CreateBook()
        {
            return View();
        }

        // 3. CREATE BOOK (POST Data)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBook(Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Add(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "เพิ่มหนังสือเรียบร้อยแล้ว!";
                return RedirectToAction(nameof(BookManagement));
            }
            return View(book);
        }

        // 4. DELETE BOOK
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(BookManagement));
        }

        // GET: /Admin/EditBook/5
        public async Task<IActionResult> EditBook(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            ViewData["Title"] = $"Edit: {book.Title}";
            return View(book);
        }

        // POST: /Admin/EditBook/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBook(int id, [Bind("Id,Title,Author,Publisher,Category,Description,OriginalPrice,SalePrice,CoverImageUrl")] Book book)
        {
            if (id != book.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Update the book entity in the database
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"หนังสือ '{book.Title}' ได้รับการอัปเดตเรียบร้อยแล้ว!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Handle concurrency errors (rare, but good practice)
                    if (!_context.Books.Any(e => e.Id == book.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(BookManagement));
            }
            // If model state is invalid, return to the edit view with the book data
            ViewData["Title"] = $"Edit: {book.Title}";
            return View(book);
        }
        // Inside AdminController.cs

        // 1. LIST VIEW
        public async Task<IActionResult> PromotionManagement()
        {
            var items = await _context.Promotions
                .OrderByDescending(p => p.EventDate)
                .ToListAsync();
            return View(items);
        }

        // 2. CREATE (GET)
        public IActionResult CreatePromotion()
        {
            return View();
        }

        // 3. CREATE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePromotion(Promotion promotion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(promotion);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "บันทึกข้อมูลเรียบร้อยแล้ว";
                return RedirectToAction(nameof(PromotionManagement));
            }
            return View(promotion);
        }

        // 4. DELETE
        public async Task<IActionResult> DeletePromotion(int id)
        {
            var item = await _context.Promotions.FindAsync(id);
            if (item != null)
            {
                _context.Promotions.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(PromotionManagement));
        }

        public async Task<IActionResult> EditPromotion(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var promotion = await _context.Promotions.FindAsync(id);
            if (promotion == null)
            {
                return NotFound();
            }
            
            ViewData["Title"] = $"Edit: {promotion.Title}";
            return View(promotion);
        }

        // POST: /Admin/EditPromotion/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPromotion(int id, [Bind("Id,Title,Description,EventDate,Category,ImageUrl")] Promotion promotion)
        {
            if (id != promotion.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // This is the "U" (Update) in CRUD
                    _context.Update(promotion);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"ข่าวสาร/กิจกรรม '{promotion.Title}' ได้รับการอัปเดตเรียบร้อยแล้ว!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Promotions.Any(e => e.Id == promotion.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw; // Re-throw other concurrency exceptions
                    }
                }
                return RedirectToAction(nameof(PromotionManagement));
            }
            // If model state is invalid, return to the edit view with the data
            ViewData["Title"] = $"Edit: {promotion.Title}";
            return View(promotion);
        }
    }
}