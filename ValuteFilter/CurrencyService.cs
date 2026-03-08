using ValuteFilter.Models;

namespace ValuteFilter
{
    public class CurrencyService
    {
        public List<Curency> lst = new List<Curency>
        {
            new Curency { Id = 1, Name = "USD" },
            new Curency { Id = 2, Name = "EUR" },
            new Curency { Id = 3, Name = "GBP" }
        };
        public List<Curency> GetCurrencies()
        {
            return lst;
        }

    }
}
