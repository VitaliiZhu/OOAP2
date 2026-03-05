using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP2
{
    internal class PlasticFactory : IFacadeFactory
    {
        public SolidFacade CreateSolid(double w, double h) => new SolidFacade(w, h, 1300, "Пластиковий");
        public GlassFacade CreateGlass(double w, double h) => new GlassFacade(w, h, 1500, "Пластиковий");
    }
}
