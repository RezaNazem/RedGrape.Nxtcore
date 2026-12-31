namespace RedGrape.NxtCore.Common.Exceptions
{
    public class RgException : Exception
    {
        public RgException(int errorCode) : base()
        {
            this.ErrorCode = errorCode;
            this.Guid = Guid.NewGuid();
        }

        public RgException(string message, int errorCode) : base(message)
        {
            this.ErrorCode = errorCode;
            this.Guid = Guid.NewGuid();
        }

        public RgException(string message, Exception innerException, int errorCode)
            : base(message, innerException)
        {
            this.ErrorCode = errorCode;
            this.Guid = Guid.NewGuid();
        }

        public int ErrorCode { get; private set; }
        public Guid Guid { get; private set; }
    }
}
