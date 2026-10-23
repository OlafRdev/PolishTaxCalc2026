using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolishTaxCalc2026
{
    internal class UopCalculator
    {
        const decimal limitSkladek = 30 * 9420;
        public decimal CalculateSocialContributions(decimal brutto)
        {
            decimal emerytalna = 0.976m;
            decimal rentowa = 0.015m;
            decimal chorobowa = 0.0245m;
            decimal baza = Math.Min(brutto, limitSkladek);
            decimal skladki = baza * (emerytalna + rentowa) + brutto * chorobowa;
            return Math.Round(brutto * skladki, 2);
        }

        public decimal CalculateHealthContribution(decimal brutto,decimal skladki)
        {
            decimal baza = brutto - skladki;

            if (baza < 0) baza = 0;

            return Math.Round(baza * 0.09m, 2);
        }

        public decimal CalculateTax(decimal brutto, decimal skladki, decimal koszty = 3000m)
        {
            decimal taxBase = brutto - skladki - koszty;

            if (taxBase < 0) taxBase = 0;

            taxBase = Math.Round(taxBase, 0, MidpointRounding.AwayFromZero);

            decimal tax;

            if (taxBase <= 30000m)
            {
                tax = 0m;
            }
            else if (taxBase <= 120000m)
            {
                tax = taxBase * 0.12m - 3600m;
            }
            else
            {
                tax = 10800m + (taxBase - 120000m) * 0.32m;
            }

            if (tax < 0)
                tax = 0;

            return Math.Round(tax, 0, MidpointRounding.AwayFromZero);
        }

        public decimal CalculateSolidarityTax(decimal dochod, decimal zus, decimal koszty = 3000m)
        {
            decimal baza = dochod - zus - koszty;

            if (baza <= 1000000m)
                return 0m;

            return Math.Round((baza - 1000000m) * 0.04m, 2);
        }

        public decimal CalculateNetto(decimal brutto)
        {
            decimal zus = CalculateSocialContributions(brutto);
            decimal nfz = CalculateHealthContribution(brutto, zus);
            decimal tax = CalculateTax(brutto, zus);
            decimal soltax = CalculateSolidarityTax(brutto, zus);

            return brutto - zus - nfz - tax - soltax;
        }
    }
}
