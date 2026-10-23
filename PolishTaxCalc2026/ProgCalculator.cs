using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;

namespace PolishTaxCalc2026
{
    internal class ProgCalculator
    {
        ZusCalculator ZusCalc = new ZusCalculator();

        public decimal CalculateTax(decimal income, ZusType zusType, bool chorobowe)
        {
            decimal zus = ZusCalc.CalculateYearlyZUS(zusType, chorobowe);
            income = Math.Max(0m, income - zus);
            income = Math.Round(income, 0, MidpointRounding.AwayFromZero);
            decimal tax;

            if (income <= 30000)
            {
                tax = 0;
            }
            else if(income <= 120000)
            {
                tax = income * 0.12m - 3600;
            }
            else
            {
                tax = 10800m + (income - 120000m) * 0.32m;
            }

            if (tax < 0)
            {
                tax = 0;
            }

            return Math.Round(tax, 0, MidpointRounding.AwayFromZero);
        }


        public decimal CalculateNFZ(decimal income, ZusType zusType, bool chorobowe)
        {
            decimal zus = ZusCalc.CalculateYearlyZUS(zusType, chorobowe);
            decimal nfz = Math.Round((0.09m * ((income-zus) / 12)), 2);
            if (nfz <= 432.54m)
            {
                nfz = 432.54m;
            }
            return nfz;
        }

        public decimal CalculateYearlyNFZ(decimal income, ZusType zusType, bool chorobowe)
        {
            decimal nfz = CalculateNFZ(income, zusType, chorobowe);
            nfz = Math.Round(nfz * 12, 2);
            return nfz;
        }

        public decimal CalculateSolidarityTax(decimal income, ZusType zusType, bool chorobowe)
        {
            decimal solidarityTax = 0m;
            decimal zus = ZusCalc.CalculateYearlyZUS(zusType, chorobowe);
            income = income - zus;
            if (income > 1000000m)
            {
                solidarityTax = Math.Round((income - 1000000m) * 0.04m, 0, MidpointRounding.AwayFromZero);
            }
            return solidarityTax;
        }
    }
}
