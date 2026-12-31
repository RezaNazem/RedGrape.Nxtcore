namespace RedGrape.NxtCore.Common.Exceptions;

public interface IStringExceptions
{
    RgStringSmallThanException StringSmallThan(string propName);
    RgStringSmallThanException StringSmallThan(string propName, Exception innerException);
}
