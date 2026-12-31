namespace RedGrape.NxtCore.Common.Exceptions
{
    public class RgStringSmallThanException : RgException
    {
        public RgStringSmallThanException(string propName) : base($"{propName} is null", RgErrorCode.is_null)
        {
        }

        public RgStringSmallThanException(string propName,Exception innerException)
            : base($"{propName} is null", innerException, RgErrorCode.is_null)
        {
        }
    }
}