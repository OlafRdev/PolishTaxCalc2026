using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolishTaxCalc2026
{
    internal class LumpSumCalculator
    {
        public decimal CalculateTax(decimal revenue, LumpSumRate rate)
        {
            decimal taxRate = rate switch
            {
                LumpSumRate.Rate2 => 0.02m,
                LumpSumRate.Rate3 => 0.03m,
                LumpSumRate.Rate55 => 0.055m,
                LumpSumRate.Rate85 => 0.085m,
                LumpSumRate.Rate10 => 0.10m,
                LumpSumRate.Rate12 => 0.12m,
                LumpSumRate.Rate125 => 0.125m,
                LumpSumRate.Rate14 => 0.14m,
                LumpSumRate.Rate15 => 0.15m,
                LumpSumRate.Rate17 => 0.17m,
                _ => 0.12m
            };
            return Math.Round(revenue * taxRate, 2);
        }
        public decimal CalculateNFZ(decimal revenue)
        {
            decimal nfz = 0m;

            if (revenue < 60000m)
            {
                nfz = 498.35m;
            }
            else if (revenue >= 60000m && revenue <= 300000m)
            {
                nfz = 830.58m;
            }
            else
            {
                nfz = 1495.04m;
            }

            return nfz;
        }

        public decimal CalculateYearlyNFZ(decimal revenue)
        {
            decimal nfz = CalculateNFZ(revenue);
            nfz = Math.Round(nfz * 12, 2);
            return nfz;
        }
    }
}
