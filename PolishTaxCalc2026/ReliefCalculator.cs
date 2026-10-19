using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace PolishTaxCalc2026
{
    internal class ReliefCalculator
    {
        public decimal CalcChildrenRelief(int children)
        {
            decimal relief = 0m;

            if (children == 1)
            {
                relief = 1112.04m;
            }
            else if (children == 2)
            {
                relief = 1112.04m + 1112.04m;
            }
            else if (children == 3)
            {
                relief = 1112.04m + 1112.04m + 2000.04m;
            }
            else if(children >= 4)
            {
                relief = 1112.04m + 1112.04m + 2000.04m + 2700.00m + (children - 4) * 2700.00m;
            }
            else
            {
                relief = 0m;
            }

            return relief;
        }

        public decimal CalcIKZE(decimal contribution, bool isJDG)
        {
            decimal limit = isJDG ? 16956m : 11304m;
            return Math.Min(contribution, limit);
        }

        public decimal CalcYouthExemption(decimal revenue)
        {
            return Math.Min(Math.Max(revenue, 0m), 85528m);
        }

        public decimal CalcReturnRelief(decimal revenue)
        {
            return CalcYouthExemption(revenue);
        }
    }
}
