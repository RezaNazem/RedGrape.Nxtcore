namespace RedGrape.NxtCore.Common.Exceptions
{
    public class RgStringSmallOrEqualThanException : RgException
    {
        public RgStringSmallOrEqualThanException(string propName, int length)
            : base($"'{propName}' must be more than {length} characters long.", RgErrorCode.StringSmallOrEqualThan)
        {
        }
    }
}
