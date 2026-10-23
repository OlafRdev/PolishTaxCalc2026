using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolishTaxCalc2026
{
    class ZusCalculator
    {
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
        public decimal CalculateYearlyZUS(ZusType zusType, bool chorobowe)
        {
            decimal zus = CalculateZUS(zusType, chorobowe);
            zus = Math.Round(zus * 12, 2);
            return zus;
        }

        private const decimal FunduszPracyMonthly = 138.47m;

        public decimal CalculateYearlyDeductibleZUS(ZusType zusType, bool chorobowe)
        {
            decimal fp = zusType == ZusType.Duzy ? FunduszPracyMonthly : 0m;
            return Math.Round((CalculateZUS(zusType, chorobowe) - fp) * 12, 2);
        }
    }
}
