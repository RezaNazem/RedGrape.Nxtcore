namespace RedGrape.NxtCore.Common.Exceptions.Factory;

internal static class RgExceptionFactory
{
    private static IStringExceptions? _stringExceptions;
    private static INullableExceptions? _nullableExceptions;
    private static INumberExceptions? _numberExceptions;

    public static IStringExceptions String()
        => _stringExceptions ??= new StringExceptions();

    public static INullableExceptions Nullable()
        => _nullableExceptions ??= new NullableFactory();

    public static INumberExceptions Number()
        => _numberExceptions ??= new NumberFactory();
}
