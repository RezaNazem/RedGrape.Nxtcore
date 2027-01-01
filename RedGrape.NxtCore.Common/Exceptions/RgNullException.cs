namespace RedGrape.NxtCore.Common.Exceptions
{
    public class RgNullException : RgException
    {
        public RgNullException(string propName) 
            : base($"{propName} cannot be null.", RgErrorCode.IsNull)
        {
        }
        
    }
}