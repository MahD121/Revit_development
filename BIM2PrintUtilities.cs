namespace ReBIM121
{
    /// <summary>
    /// General utility methods for Re-BIM 121 Printables.
    /// </summary>
    internal static class ReBIM121Utilities
    {
        /// <summary>Returns the smallest of three values.</summary>
        public static double Smallest(double x, double y, double z)
        {
            if (x <= y)
                return x <= z ? x : z;
            return y <= z ? y : z;
        }
    }
}
