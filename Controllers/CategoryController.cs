using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Required for database
using HealingShelter.Data;           // Required for DbContext
using HealingShelter.Models;         // Required for Book model

namespace HealingShelter.Controllers
{
    public class CategoryController : Controller
    {
        private readonly HsDbContext _context;

        public CategoryController(HsDbContext context)
        {
            _context = context;
        }

        // GET: /Category/Index?category=นิยาย
        public async Task<IActionResult> Index(string category)
        {
            // 1. Fetch books that match the selected category
            // If no category is selected, it returns an empty list (or you can remove the Where to show all)
            var books = string.IsNullOrEmpty(category) 
                ? new List<Book>() 
                : await _context.Books.Where(b => b.Category == category).ToListAsync();

            // 2. Pass data to View for the header
            ViewData["Title"] = string.IsNullOrEmpty(category) ? "หมวดหมู่ทั้งหมด" : category;
            ViewBag.CurrentCategory = category;

            // 3. Return the specific view file "Category.cshtml"
            return View("Category", books);
        }
    }
}