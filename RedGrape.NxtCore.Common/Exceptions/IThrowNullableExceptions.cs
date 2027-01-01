namespace RedGrape.NxtCore.Common.Exceptions;

public interface IThrowNullableExceptions
{
    void IsNull(string propName, object? propValue);
}
