namespace RedGrape.NxtCore.Common.Exceptions;

public interface IThrowStringExceptions
{
    void SmallThan(string propName, string propValue, int lenght);
    void SmallOrEqualThan(string propName, string propValue, int lenght);
    void OutOfBounds(string propName, string propValue, int min, int max);
}
