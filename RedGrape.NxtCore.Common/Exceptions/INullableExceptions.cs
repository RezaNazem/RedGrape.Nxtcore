namespace RedGrape.NxtCore.Common.Exceptions;

public interface INullableExceptions
{
    RgNullException IsNull();
    RgNullException IsNull(string msg);
    RgNullException IsNull(Exception innerException);
    RgNullException IsNull(string msg, Exception innerException);
}
