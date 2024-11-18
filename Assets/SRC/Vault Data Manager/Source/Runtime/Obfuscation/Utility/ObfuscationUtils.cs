namespace VDM.Obfuscation
{

    /// <summary>
    /// Provides utility methods to work with different obfuscation techniques.
    /// </summary>
    public static class ObfuscationUtils
    {

        /// <summary>
        /// Retrieves an obfuscation method object based on the specified obfuscation method.
        /// </summary>
        /// <param name="method">The obfuscation method to use (e.g., None, Base64, Binary, Hexadecimal).</param>
        /// <returns>An implementation of the <see cref="IObfuscationMethod"/> interface for the given method, or <c>null</c> if no method is specified.</returns>
        /// <exception cref="UnsupportedObfuscationMethodException">Thrown if an unsupported obfuscation method is provided.</exception>
        public static IObfuscationMethod GetObfuscationObject(ObfuscationMethod? method)
        {
            if (method == null) { return null; }
            switch (method)
            {
                case ObfuscationMethod.None:
                    return new None();
                case ObfuscationMethod.Base64:
                    return new Base64();
                case ObfuscationMethod.Binary:
                    return new Binary();
                case ObfuscationMethod.Hexidecimal:
                    return new Hexidecimal();
                default:
                    throw new UnsupportedObfuscationMethodException($"{method} is not a supported Obfuscation Method.");
            }
        }

        /// <summary>
        /// Detects which obfuscation method was used to obfuscate the given data.
        /// </summary>
        /// <param name="data">The data to inspect for obfuscation.</param>
        /// <returns>The detected obfuscation method (e.g., Base64, Binary, Hexadecimal), or <see cref="ObfuscationMethod.None"/> if the data does not match any supported methods.</returns>
        public static ObfuscationMethod? DetectObfuscationMethod(string data)
        {
            if (new Base64().Validate(data) == true)
            {
                return ObfuscationMethod.Base64;
            }
            else if (new Binary().Validate(data) == true)
            {
                return ObfuscationMethod.Binary;
            }
            else if (new Hexidecimal().Validate(data) == true)
            {
                return ObfuscationMethod.Hexidecimal;
            }
            else
            {
                return ObfuscationMethod.None;
            }
        }
    }
}