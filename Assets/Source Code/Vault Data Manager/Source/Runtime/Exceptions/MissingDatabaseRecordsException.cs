namespace VDM
{
    using System;

    public class MissingDatabaseRecordsException : Exception
    {
        public MissingDatabaseRecordsException() : base() { }

        public MissingDatabaseRecordsException(string message) : base(message) { }
    }
}