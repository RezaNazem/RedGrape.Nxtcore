using RedGrape.NxtCore.Common.Exceptions;

namespace RedGrape.NxtCore.Common.Exceptions.Factory;

internal class StringExceptions : IStringExceptions
{
    public RgStringSmallThanException StringSmallThan(string propName)
        => new RgStringSmallThanException(propName);

    public RgStringSmallThanException StringSmallThan(string propName, Exception innerException)
        => new RgStringSmallThanException(propName, innerException);
}
