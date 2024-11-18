namespace VDM
{
    using System;

    public class UnsupportedObfuscationMethodException : Exception
    {
        public UnsupportedObfuscationMethodException() : base() { }

        public UnsupportedObfuscationMethodException(string message) : base(message) { }
    }
}