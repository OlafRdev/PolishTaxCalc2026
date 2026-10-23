using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolishTaxCalc2026
{
    internal class LumpSumCalculator
    {
        public decimal CalculateTax(decimal revenue, LumpSumRate rate, decimal zus)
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

            decimal nfz = CalculateYearlyNFZ(revenue);
            decimal baza = revenue - zus - nfz * 0.5m;
            if (baza < 0) baza = 0;
            baza = Math.Round(baza, 0, MidpointRounding.AwayFromZero);
            return Math.Round(baza * taxRate, 0, MidpointRounding.AwayFromZero);
        }


        public decimal CalculateNFZ(decimal revenue)
        {
            if (revenue <= 60000m) return 498.35m;
            if (revenue <= 300000m) return 830.58m;
            return 1495.04m;
        }

        public decimal CalculateYearlyNFZ(decimal revenue)
        {
            return Math.Round(CalculateNFZ(revenue) * 12, 2);
        }
    }
}
