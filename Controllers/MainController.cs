using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Required for ToListAsync
using HealingShelter.Data;           // Required for HsDbContext
using HealingShelter.Models;         // Required for Book model

namespace HealingShelter.Controllers
{
    public class MainController : Controller
    {
        private readonly HsDbContext _context;

        // 1. Constructor: Inject the database connection
        public MainController(HsDbContext context)
        {
            _context = context;
        }

        // GET: /Main/Main
        // This SINGLE method handles both the Book Grid and the Navbar Categories
        public async Task<IActionResult> Main()
        {
            // Task A: Fetch all books for the main page grid (The Model)
            var books = await _context.Books.ToListAsync();

            // Task B: Fetch unique categories for the Navbar Dropdown (The ViewBag)
            var categories = await _context.Books
                .Select(b => b.Category)
                .Distinct()
                .ToListAsync();

            // Store categories in ViewBag so _Layout.cshtml can access them
            ViewBag.Categories = categories;

            // Send the list of books to the View
            return View(books);
        }

        // GET: /Main/BookDetail/5
        public async Task<IActionResult> BookDetail(int id)
        {
            if (id == 0) return NotFound();

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            return View(book);
        }
    }
}