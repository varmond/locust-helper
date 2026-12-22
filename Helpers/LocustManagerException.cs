using System;

namespace Company
{
    public class LocustManagerException : Exception
    {
        public LocustManagerException(string message, Exception innerException) : base(message, innerException)
        {
            
        }
    }
}