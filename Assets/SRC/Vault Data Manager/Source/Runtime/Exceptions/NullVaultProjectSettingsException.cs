namespace VDM
{
    using System;

    public class NullVaultProjectSettingsException : Exception
    {
        public NullVaultProjectSettingsException() : base() { }

        public NullVaultProjectSettingsException(string message) : base(message) { }
    }
}