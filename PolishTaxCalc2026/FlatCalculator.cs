using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;

namespace PolishTaxCalc2026
{
    internal class FlatCalculator
    {
        ZusCalculator ZusCalc = new ZusCalculator();

        const decimal limitSkladki = 14100m;
        public decimal CalculateTax(decimal income, ZusType zusType, bool chorobowe)
        {
            decimal zus = ZusCalc.CalculateYearlyZUS(zusType, chorobowe);
            decimal nfz = CalculateYearlyNFZ(income, zusType, chorobowe);

            decimal baza = income - zus - Math.Min(nfz, limitSkladki);
            if (baza < 0) baza = 0;

            baza = Math.Round(baza, 0, MidpointRounding.AwayFromZero);
            return Math.Round(baza * 0.19m, 0, MidpointRounding.AwayFromZero);
        }

        public decimal CalculateNFZ(decimal income, ZusType zusType, bool chorobowe)
        {
            decimal zus = ZusCalc.CalculateYearlyZUS(zusType, chorobowe);
            decimal nfz = Math.Round((0.049m * ((income-zus)/12)), 2);
            if(nfz <= 432.54m)
            {
                nfz = 432.54m;
            }
            return nfz;
        }

        public decimal CalculateYearlyNFZ(decimal income, ZusType zusType, bool chorobowe)
        {
            decimal nfz = CalculateNFZ(income, zusType, chorobowe);
            nfz = Math.Round(nfz*12, 2);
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

