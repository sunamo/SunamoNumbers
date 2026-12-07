namespace SunamoNumbers;

// Math Helper - provides greatest common factor and lowest common factor calculations.
/// <summary>
/// Represents the MH type.
/// </summary>
public class MH
{
    /// <summary>
    /// HCF.
    /// </summary>
    /// <param name="firstNumber">The first number.</param>
    /// <param name="secondNumber">The second number.</param>
    /// <returns>The HCF result.</returns>
    public static int HCF(int firstNumber, int secondNumber)
    {
        if (firstNumber == 0 || secondNumber == 0)
            return 0;

        int highestCommonFactor = 1, currentCounter = 1;

        while (currentCounter <= Math.Min(firstNumber, secondNumber))
        {
            if (firstNumber % currentCounter == 0 && secondNumber % currentCounter == 0) highestCommonFactor = currentCounter;

            currentCounter++;
        }

        return highestCommonFactor;
    }

    /// <summary>
    /// Lowest common factor greater than 1; use <see cref="HCF"/> for the highest one.
    /// </summary>
    /// <param name="firstNumber">The first number.</param>
    /// <param name="secondNumber">The second number.</param>
    /// <returns>The lowest common factor, 1 for coprime numbers, 0 when either number is 0.</returns>
    public static int LCF(int firstNumber, int secondNumber)
    {
        if (firstNumber == 0 || secondNumber == 0)
            return 0;

        var limit = Math.Min(Math.Abs(firstNumber), Math.Abs(secondNumber));
        for (var divisor = 2; divisor <= limit; divisor++)
            if (firstNumber % divisor == 0 && secondNumber % divisor == 0)
                return divisor;

        return 1;
    }
}
