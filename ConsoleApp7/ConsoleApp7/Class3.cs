using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    public class Sensorkelvin
    {
        public double temperaturakelvin { get; set; }

        public Sensorkelvin(double temp)
        {
            temperaturakelvin = temp;
        }
        public double obterkelvin()
        {
            return temperaturakelvin;
        }
    }
}
