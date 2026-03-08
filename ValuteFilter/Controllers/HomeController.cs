using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ValuteFilter.Data;
using ValuteFilter.Filters;

namespace ValuteFilter.Controllers
{
    public class HomeController : Controller
    {
        private readonly ValuteFilterContext _context;

        public HomeController(ValuteFilterContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            string currency = "USD";

            if (!string.IsNullOrEmpty(userId))
            {
                var user = _context.Users.FirstOrDefault(x => x.Id.ToString() == userId);
                currency = user?.Currency ?? "USD";
            }

            ViewBag.Currency = currency;
            ViewBag.UserName = User.Identity?.Name;
            return View();
        }

        public IActionResult ChangeCurrency()
        {
            return View();
        }

        [HttpPost]
        [ServiceFilter(typeof(CurrencyResourceFilter))]
        public IActionResult ChangeCurrency(string currency)
        {            
            return RedirectToAction("Index");
        }
    }
}