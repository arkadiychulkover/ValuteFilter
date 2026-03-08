using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using ValuteFilter.Data;

namespace ValuteFilter.Filters
{
    public class CurrencyResourceFilter : Attribute, IResourceFilter
    {
        private readonly ValuteFilterContext _dbContext;

        public CurrencyResourceFilter(ValuteFilterContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            var currency = context.HttpContext.Request.Form["currency"].ToString();
            var userId = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            Console.WriteLine($"Currency: {currency}, UserId: {userId}");

            if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(currency))
            {
                var user = _dbContext.Users.FirstOrDefault(x => x.Id.ToString() == userId);
                if (user != null)
                {
                    user.Currency = currency;
                    _dbContext.SaveChanges();
                    Console.WriteLine($"Updated user {user.Username} with currency {currency}");
                }
            }
        }

        public void OnResourceExecuted(ResourceExecutedContext context)
        {
        }
    }
}