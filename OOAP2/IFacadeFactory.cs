using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP2
{
    internal interface IFacadeFactory
    {
        SolidFacade CreateSolid(double w, double h);
        GlassFacade CreateGlass(double w, double h);
    }
}
