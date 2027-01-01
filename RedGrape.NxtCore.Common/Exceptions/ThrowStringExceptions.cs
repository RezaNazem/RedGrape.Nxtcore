namespace RedGrape.NxtCore.Common.Exceptions;

internal class ThrowStringExceptions : IThrowStringExceptions
{
    public void SmallThan(string propName, string propValue, int lenght)
    {

        if (string.IsNullOrWhiteSpace(propValue) || propValue.Length < lenght)
            throw new RgStringSmallThanException(propName, lenght);
    }
    
    public void SmallOrEqualThan(string propName, string propValue, int lenght)
    {
        if (string.IsNullOrWhiteSpace(propValue) || propValue.Length <= lenght)
            throw new RgStringSmallOrEqualThanException(propName, lenght);
    }

    public void OutOfBounds(string propName, string propValue, int min, int max)
    {
        if (propValue is null)
            throw new RgStringOutOfBoundsException(propName, min, max);

        if (propValue.Length > max && propValue.Length < min)
            throw new RgStringOutOfBoundsException(propName, min, max);
    }
}
