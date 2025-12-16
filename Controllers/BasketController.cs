using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HealingShelter.Data;
using HealingShelter.Models;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HealingShelter.Controllers
{
    public class BasketController : Controller
    {
        // GET: /<controller>/
        public IActionResult Basket()
        {
            return View();
        }
        public IActionResult Address()
        {
            return View("Address");
        }
        

        private readonly HsDbContext _db;

        public BasketController(HsDbContext db)
        {
            _db = db;
        }

        public IActionResult Payment()
        {
            IEnumerable<Payment> allPayments = _db.Payments.ToList();
            return View(allPayments);
        }

        [HttpGet]
        public IActionResult AddPayment()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddPayment(Payment payment)
        {
            if (ModelState.IsValid)
            {
                _db.Payments.Add(payment);
                _db.SaveChanges();
                return RedirectToAction("Payment");
            }

            return View(payment);
        }
    }
}

