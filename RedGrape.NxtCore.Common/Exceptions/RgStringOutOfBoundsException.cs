namespace RedGrape.NxtCore.Common.Exceptions;

public class RgStringOutOfBoundsException : RgException
{
    public RgStringOutOfBoundsException(string propName , int min, int max)
        : base($"'{propName}' must be between {min} and {max}." , RgErrorCode.OutOfBounds )
    {
            
    }
}