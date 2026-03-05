using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP2
{
    internal class PaintedFactory : IFacadeFactory
    {
        public SolidFacade CreateSolid(double w, double h) => new SolidFacade(w, h, 1600, "Фарбований");
        public GlassFacade CreateGlass(double w, double h) => new GlassFacade(w, h, 1850, "Фарбований");
    }
}
