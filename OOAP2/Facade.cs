using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP2
{
    internal abstract class Facade
    {
        public double Width { get; set; }
        public double Height { get; set; }
        protected double PricePerMeter { get; set; }
        public string MaterialName { get; protected set; }
        public string TypeName { get; protected set; }

        public Facade(double width, double height, double price, string material, string type)
        {
            Width = width;
            Height = height;
            PricePerMeter = price;
            MaterialName = material;
            TypeName = type;
        }

        public double GetArea() => Width * Height;

        // Віртуальний метод для розрахунку вартості (можна перевизначити для вітрин)
        public virtual double GetCost() => GetArea() * PricePerMeter;

        public void PrintInfo()
        {
            Console.WriteLine($"- {MaterialName} {TypeName}: {Width}x{Height} м (Площа: {GetArea():F2} м²), Вартість: {GetCost():F2} грн.");
        }
    }
}
