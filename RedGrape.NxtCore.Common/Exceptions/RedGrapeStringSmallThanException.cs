namespace RedGrape.NxtCore.Common.Exceptions
{
    public class RedGrapeStringSmallThanEception : RedGrapeException
    {
        public RedGrapeStringSmallThanEception(string propName) : base($"{propName} is null", RedGrapeErrorCode.is_null)
        {
        }

        public RedGrapeStringSmallThanEception(string propName,Exception innerException)
            : base($"{propName} is null", innerException, RedGrapeErrorCode.is_null)
        {
        }
    }
}