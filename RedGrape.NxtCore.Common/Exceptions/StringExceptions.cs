namespace RedGrape.NxtCore.Common.Exceptions;

internal class StringExceptions : IStringExceptions
{
    public RgStringSmallThanException StringSmallThan(string propName)
        => new RgStringSmallThanException(propName);

    public RgStringSmallThanException StringSmallThan(string propName, Exception innerException)
        => new RgStringSmallThanException(propName, innerException);
}
