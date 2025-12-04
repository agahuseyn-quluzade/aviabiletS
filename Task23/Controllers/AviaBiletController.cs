using Microsoft.AspNetCore.Mvc;
using Task23.Models;

namespace Task23.Controllers
{
    public class AviaBiletController : Controller
    {
        public IActionResult Index()
        {
            List<Aviabilet> aviabilets = new()
            {
                new Aviabilet
                {
                    Id = 1,
                    Country = "Azerbaycan",
                    City = "Baku",
                    BiletPrice = 250,
                    Baqaj = 20,
                    Category = "Economy"
                },
                new Aviabilet
                {
                    Id = 2,
                    Country = "Turkiye",
                    City = "Istanbul",
                    BiletPrice = 600,
                    Baqaj = 30,
                    Category = "Standard"
                },
                new Aviabilet
                {
                    Id = 3,
                    Country = "Almanya",
                    City = "Berlin",
                    BiletPrice = 1500,
                    Baqaj = 40,
                    Category = "Premium"
                }
            };

            return View(aviabilets);
        }
    }
}
