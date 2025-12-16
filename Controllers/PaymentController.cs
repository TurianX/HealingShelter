using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealingShelter.Data;
using HealingShelter.Models;

namespace HealingShelter.Controllers
{
    public class PaymentController : Controller
    {
        private readonly HsDbContext _db;

        public PaymentController(HsDbContext db)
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

