namespace RedGrape.NxtCore.Common.Exceptions
{
    public class RgStringSmallThanException : RgException
    {
        public RgStringSmallThanException(string propName,int length) 
            : base($"'{propName}' must be at least {length} characters long.", RgErrorCode.IsNull)
        {
        }
    }
}