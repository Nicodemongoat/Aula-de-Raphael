using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    public class kelvinAdapter : ISensorTemperatura

    { 
    public Sensorkelvin adapter {  get; set; }
        public kelvinAdapter(Sensorkelvin sensorkelvin) 
        {
         adapter = sensorkelvin;
        }
    public double obtercelsius()
        {
            double kelvin = adapter.obterkelvin();
            return (kelvin - 273) ;
        }
    }
    
    
}
