namespace VDM
{
    using System;

    public class StorageIntegrationException : Exception
    {
        public StorageIntegrationException() : base() { }

        public StorageIntegrationException(string message) : base(message) { }
    }
}