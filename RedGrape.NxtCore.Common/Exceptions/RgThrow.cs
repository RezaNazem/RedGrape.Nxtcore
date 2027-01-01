namespace RedGrape.NxtCore.Common.Exceptions;

public static class RgThrow
{
    private static IThrowStringExceptions? _stringExceptions;
    private static IThrowNullableExceptions? _nullableExceptions;
    private static INumberExceptions? _numberExceptions;

    public static IThrowStringExceptions String
        => _stringExceptions ??= new ThrowStringExceptions();

    public static IThrowNullableExceptions Nullable
        => _nullableExceptions ??= new ThrowNullableFactory();

    public static INumberExceptions Number
        => _numberExceptions ??= new NumberFactory();
}
