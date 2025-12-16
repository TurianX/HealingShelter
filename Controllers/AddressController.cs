using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HealingShelter.Models;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HealingShelter.Controllers
{
    public class AddressController : Controller
    {
        public IActionResult Address()
        {
            return View();
        }
    }
}

