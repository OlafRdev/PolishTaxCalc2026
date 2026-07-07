using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolishTaxCalc2026
{
    internal class FlatCalculator
    {
        public decimal CalculateTax(decimal income, ZusType zusType, bool chorobowe)
        {
            decimal zus = CalculateYearlyZUS(zusType, chorobowe);
            decimal tax = (income - zus) * 0.19m;
            tax = Math.Round(tax, 2);
            return tax;
        }

        public decimal CalculateNFZ(decimal income)
        {
            decimal nfz = Math.Round((0.049m * (income/12)), 2);
            if(nfz <= 432.54m)
            {
                nfz = 432.54m;
            }
            return nfz;
        }

        public decimal CalculateZUS(ZusType zusType, bool chorobowe)
        {
            switch (zusType)
            {
                case ZusType.UlgaStart:
                    return 0m;

                case ZusType.Preferencyjny:
                    return chorobowe ? 456.18m : 420.86m;

                case ZusType.Duzy:
                    return chorobowe ? 1926.76m : 1788.29m;

                default:
                    return 1926.76m;
            }
        }
        public decimal CalculateYearlyNFZ(decimal income)
        {
            decimal nfz = CalculateNFZ(income);
            nfz = Math.Round(nfz*12, 2);
            return nfz;
        }
        public decimal CalculateYearlyZUS(ZusType zusType, bool chorobowe)
        {
            decimal zus = CalculateZUS(zusType, chorobowe);
            zus = Math.Round(zus * 12, 2);
            return zus;
        }

        public decimal CalculateSolidarityTax(decimal income, ZusType zusType, bool chorobowe)
        {
            decimal solidarityTax = 0m;
            decimal zus = CalculateYearlyZUS(zusType, chorobowe);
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

