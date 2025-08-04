using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PART02Q01
{
    internal interface IRectangle : ISHAPE
    {
        public double Length { get; set; }
        public double Width { get; set; }
    }
}
