using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR
{
    public class BMCalculator
    {
        public double CalculateBMi(double height, double weight)
        {
            if(height==0||weight==0)
                return 0;

            return weight/(height*height);
        }
    }
}
