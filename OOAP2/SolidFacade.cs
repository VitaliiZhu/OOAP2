using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP2
{
    internal class SolidFacade : Facade
    {
        public SolidFacade(double w, double h, double price, string mat)
            : base(w, h, price, mat, "суцільний") { }
    }
}
