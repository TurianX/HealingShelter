using System.Collections.Generic;
using HealingShelter.Models;

namespace HealingShelter.ViewModels
{
    public class PromotionViewModel
    {
        // List 1: For the Event & Promotion sections
        public List<Promotion> Promotions { get; set; }

        // List 2: For the "New Arrivals" (Books) section
        public List<Book> NewArrivalBooks { get; set; }
    }
}