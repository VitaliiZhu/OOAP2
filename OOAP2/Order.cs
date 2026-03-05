using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP2
{
    internal class Order
    {
        private readonly List<Facade> _items = new List<Facade>();
        private readonly IFacadeFactory _factory;

        public Order(IFacadeFactory factory)
        {
            _factory = factory;
        }

        public void AddSolid(double w, double h) => _items.Add(_factory.CreateSolid(w, h));
        public void AddGlass(double w, double h) => _items.Add(_factory.CreateGlass(w, h));

        public void PrintSummary()
        {
            double total = 0;
            Console.WriteLine("\n--- ДЕТАЛІ ЗАМОВЛЕННЯ ---");
            foreach (var item in _items)
            {
                item.PrintInfo();
                total += item.GetCost();
            }
            Console.WriteLine("-------------------------");
            Console.WriteLine($"ЗАГАЛЬНА СУМА: {total:F2} грн.\n");
        }
    }
}
