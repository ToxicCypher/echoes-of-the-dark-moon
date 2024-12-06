namespace VDM.Obfuscation
{
    /// <summary>
    /// Enum representing the different obfuscation methods available for data obfuscation.
    /// </summary>
    public enum ObfuscationMethod
    {
        /// <summary>
        /// No obfuscation applied to the data.
        /// </summary>
        None,

        /// <summary>
        /// Base64 encoding used for obfuscation.
        /// </summary>
        Base64,

        /// <summary>
        /// Binary obfuscation used to transform data into binary format.
        /// </summary>
        Binary,

        /// <summary>
        /// Hexadecimal obfuscation used to transform data into a hexadecimal representation.
        /// </summary>
        Hexidecimal
    }
}