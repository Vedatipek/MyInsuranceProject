using System;
using System.Linq;
using System.Web.Mvc;
using YourNamespace.Models;

namespace YourNamespace.Controllers
{
    public class InsureeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext(); // Database context

        // GET: Insuree/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Insuree/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType")] Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                // Start with a base of $50/month
                decimal quote = 50m;

                // Calculate age
                int age = DateTime.Now.Year - insuree.DateOfBirth.Year;
                if (insuree.DateOfBirth > DateTime.Now.AddYears(-age)) age--;

                // Age-based pricing
                if (age <= 18)
                    quote += 100;
                else if (age >= 19 && age <= 25)
                    quote += 50;
                else
                    quote += 25;

                // Car year pricing
                if (insuree.CarYear < 2000)
                    quote += 25;
                if (insuree.CarYear > 2015)
                    quote += 25;

                // Car make/model pricing
                if (insuree.CarMake.ToLower() == "porsche")
                {
                    quote += 25;
                    if (insuree.CarModel.ToLower() == "911 carrera")
                        quote += 25;
                }

                // Add $10 per speeding ticket
                quote += insuree.SpeedingTickets * 10;

                // DUI surcharge: add 25%
                if (insuree.DUI)
                    quote *= 1.25m;

                // Full coverage surcharge: add 50%
                if (insuree.CoverageType.ToLower() == "full")
                    quote *= 1.5m;

                // Assign calculated quote to the object
                insuree.Quote = quote;

                // Save to database
                db.Insurees.Add(insuree);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(insuree);
        }

        // GET: Insuree/Admin
        public ActionResult Admin()
        {
            // Get all insurees from database to display quotes
            var insurees = db.Insurees.ToList();
            return View(insurees);
        }

        // GET: Insuree/Index
        public ActionResult Index()
        {
            return View(db.Insurees.ToList());
        }
    }
}
