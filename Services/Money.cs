namespace WinFormsApp2.Services
{
    /// <summary>
    /// Raised when input or business data breaks a rule. Forms show the message.
    /// </summary>
    public sealed class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }

    /// <summary>
    /// Money rules: decimal only, 2 decimal places, midpoint away from zero.
    /// </summary>
    public static class Money
    {
        public static decimal Round(decimal value) =>
            Math.Round(value, 2, MidpointRounding.AwayFromZero);

        /// <summary>
        /// Line total after discount, rounded to 2 decimal places.
        /// </summary>
        public static decimal LineTotal(int qty, decimal unitPrice, decimal discountPercent)
        {
            decimal gross = qty * unitPrice;
            decimal discount = (discountPercent / 100m) * gross;
            return Round(gross - discount);
        }
    }
}
