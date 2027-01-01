namespace RedGrape.NxtCore.Common.Exceptions;

internal class ThrowNullableFactory : IThrowNullableExceptions
{
    public void IsNull(string propName , object? propValue)
    {
        if (propValue == null)
            throw new RgNullException(propName);
    }
    
}
