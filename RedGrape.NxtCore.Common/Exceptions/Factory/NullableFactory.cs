using RedGrape.NxtCore.Common.Exceptions;

namespace RedGrape.NxtCore.Common.Exceptions.Factory;

internal class NullableFactory : INullableExceptions
{
    public RgNullException IsNull()
        => new RgNullException();

    public RgNullException IsNull(string msg)
        => new RgNullException(msg);

    public RgNullException IsNull(Exception innerException)
        => new RgNullException(innerException);

    public RgNullException IsNull(string msg, Exception innerException)
        => new RgNullException(msg, innerException);
}
