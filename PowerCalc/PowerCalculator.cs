using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerCalc
{
    public class PowerCalculator
    {
        public int CalculatePower(int alap, int hatvany)
        {
            int vegOsszeg = 0;
            if (hatvany >= 0)
            {
                for (int i = 1; i < hatvany; i++)
                {
                    vegOsszeg += alap * alap;
                }

                if (alap == 1 && hatvany > 0)
                {
                    vegOsszeg = 1;
                }
                if (hatvany == 0 && alap == 0)
                {
                    vegOsszeg = 1;
                }
                if (alap == 0 && hatvany != 0)
                {
                    vegOsszeg = 0;
                }
            }

            
            
            else
            {
                for (int i = 1; i < hatvany; i--)
                {
                    vegOsszeg -= 1/ alap * alap;
                    //if (hatvany == 0)
                    //{
                    //    vegOsszeg = 1;
                    //}
                }
            }

            return vegOsszeg;
        }

        static void Main(string[] args)
        {
            //Console.WriteLine("alső szám: ");
            //int elso = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("alső szám: ");
            //int masodik = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine(PowerCalculator.);

            var Powercalc = new PowerCalculator();
            int sz1 = 2;
            int sz2 = 3;
            int res = Powercalc.CalculatePower(sz1, sz2);

            Console.WriteLine(res);

            Console.ReadKey();
        }
    }
}
