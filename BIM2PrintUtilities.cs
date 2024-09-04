using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIM2Print
{
    class BIM2PrintUtilities
    {
        public static double smallest(double x, double y, double z)
        {
            double min = x;

            if (x <= y)
            {
                if (x <= z)
                    min = x;
                else
                    min = z;
            }
            else
            {
                if (y <= z)
                    min = y;
                else
                    min = z;
            }

            return min;
        }
    }
}
