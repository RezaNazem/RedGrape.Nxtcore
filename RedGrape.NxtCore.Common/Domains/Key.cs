namespace RedGrape.NxtCore.Common.Domains;

public class Key(long id) : IKey
{
    public long Id { get; } = id;
}