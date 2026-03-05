using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP2
{
    internal class GlassFacade : Facade
    {
        public GlassFacade(double w, double h, double price, string mat)
            : base(w, h, price, mat, "вітрина") { }

        // Додаємо фіксовану вартість за роботу зі склом/фрезерування
        public override double GetCost() => (GetArea() * PricePerMeter) + 100;
    }
}
