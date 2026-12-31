namespace RedGrape.NxtCore.Common.Exceptions
{
    public class RgNullException : RgException
    {
        public RgNullException() : base("value is null", RgErrorCode.is_null)
        {
        }

        public RgNullException(string msg) : base(msg, RgErrorCode.is_null)
        {
        }

        public RgNullException(Exception innerException)
            : base("value is null", innerException, RgErrorCode.is_null)
        {
        }

        public RgNullException(string msg , Exception innerException)
            : base(msg, innerException, RgErrorCode.is_null)
        {
        }
    }
}