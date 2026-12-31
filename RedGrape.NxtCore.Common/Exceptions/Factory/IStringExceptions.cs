using RedGrape.NxtCore.Common.Exceptions;

namespace RedGrape.NxtCore.Common.Exceptions.Factory;

public interface IStringExceptions
{
    RgStringSmallThanException StringSmallThan(string propName);
    RgStringSmallThanException StringSmallThan(string propName, Exception innerException);
}
