using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace cidigo_corrido
{
    public class Triangulo
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public double Areas()
        {
            double p = (A + B + C) / 2.0;
            return Math.Sqrt(p*(p - A) * (p - B) * (p - C) );
        }
    }
}