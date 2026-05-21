namespace CpfLookup.Domain.Common;

public static class CpfUtils
{
    public static string CalculateChecksum(string firstNineDigits)
    {
        if (firstNineDigits.Length != 9 || !firstNineDigits.All(char.IsDigit))
            throw new ArgumentException("Must be exactly 9 digits.");

        int[] digits = firstNineDigits.Select(c => int.Parse(c.ToString())).ToArray();

        int sum1 = 0;
        for (int i = 0; i < 9; i++)
        {
            sum1 += digits[i] * (10 - i);
        }
        int rem1 = sum1 % 11;
        int d1 = rem1 < 2 ? 0 : 11 - rem1;

        int sum2 = 0;
        for (int i = 0; i < 9; i++)
        {
            sum2 += digits[i] * (11 - i);
        }
        sum2 += d1 * 2;
        int rem2 = sum2 % 11;
        int d2 = rem2 < 2 ? 0 : 11 - rem2;

        return firstNineDigits + d1 + d2;
    }

    public static string ExtractMiddleDigits(string maskedCpf)
    {
        // Expecting ***.123.456-** or similar
        var digitsOnly = new string(maskedCpf.Where(char.IsDigit).ToArray());
        return digitsOnly;
    }
}
