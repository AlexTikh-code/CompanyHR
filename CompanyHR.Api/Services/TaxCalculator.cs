namespace CompanyHR.Api.Services;

// Pure function: reads its input, returns a value, no shared state → safe in parallel
public static class TaxCalculator
{
    // Simplified teaching brackets, NOT real tax rules
    private static readonly (decimal UpTo, decimal Rate)[] Brackets =
            [(50_000m, 0.15m), (100_000m, 0.20m), (decimal.MaxValue, 0.25m)];

    public static decimal AnnualTax(decimal salary)
    {
        decimal tax = 0, lower = 0;
        foreach (var (upTo, rate) in Brackets)
        {
            if (salary <= lower) break;
            tax += (Math.Min(salary, upTo) - lower) * rate;
            lower = upTo;
        }
        decimal total = 0; // 12 monthly payslips, rounded
        for (int month = 0; month < 12; month++)
            total += Math.Round(tax / 12, 2);
        return total;
    }
}

