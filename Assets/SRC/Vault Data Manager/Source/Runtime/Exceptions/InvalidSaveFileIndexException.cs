namespace VDM
{
    using System;

    public class InvalidSaveFileIndexException : Exception
    {
        public InvalidSaveFileIndexException() : base() { }

        public InvalidSaveFileIndexException(string message) : base(message) { }
    }
}