using RedGrape.NxtCore.Common.Exceptions;

namespace RedGrape.NxtCore.Common.Exceptions.Factory;

public interface INullableExceptions
{
    RgNullException IsNull();
    RgNullException IsNull(string msg);
    RgNullException IsNull(Exception innerException);
    RgNullException IsNull(string msg, Exception innerException);
}
