namespace HectorHelp.Services.Exceptions
{
    using System;
    using System.Runtime.Serialization;

    [Serializable]
    public class InvalidStartException : Exception
    {
        public InvalidStartException()
        {
        }

        public InvalidStartException(string message)
            : base(message)
        {
        }

        public InvalidStartException(string message, Exception inner)
            : base(message, inner)
        {
        }

        protected InvalidStartException(
            SerializationInfo info,
            StreamingContext context)
            : base(info, context)
        {
        }
    }
}
