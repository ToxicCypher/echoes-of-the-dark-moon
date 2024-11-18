namespace VDM
{
    using System;

    public class ReadSaveFileException : Exception
    {
        public ReadSaveFileException() : base() { }

        public ReadSaveFileException(string message) : base(message) { }
    }
}