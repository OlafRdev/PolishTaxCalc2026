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
            income = income - zus;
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
            
            tax = Math.Round(tax, 2);
            return tax;
        }

        public decimal CalculateMarriageTax(decimal income, decimal spouseIncome, ZusType zusType, bool chorobowe)
        {
            decimal zus = ZusCalc.CalculateYearlyZUS(zusType, chorobowe);

            decimal myTaxBase = income - zus;

            decimal totalIncome = myTaxBase + spouseIncome;

            decimal halfIncome = totalIncome / 2;

            decimal tax;

            if (halfIncome <= 30000m)
            {
                tax = 0m;
            }
            else if (halfIncome <= 120000m)
            {
                tax = halfIncome * 0.12m - 3600m;
            }
            else
            {
                tax = 10800m + (halfIncome - 120000m) * 0.32m;
            }

            if (tax < 0)
            {
                tax = 0;
            }

            return Math.Round(tax * 2, 2);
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
                solidarityTax = (income - 1000000m) * 0.04m;
                solidarityTax = Math.Round(solidarityTax, 2);
            }
            return solidarityTax;
        }
    }
}
