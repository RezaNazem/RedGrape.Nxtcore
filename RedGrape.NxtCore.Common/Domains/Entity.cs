using RedGrape.NxtCore.Common.Exceptions.Factory;

namespace RedGrape.NxtCore.Common.Domains;

public class Entity(IKey id) : IEntity , IEquatable<Entity>
{
    public IKey Id { get; } = id ?? throw RgExceptionFactory.Nullable().IsNull();


    public bool Equals(Entity? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null)
            return false;

        return Id.Equals(other.Id);
    }
    
    public override bool Equals(object? obj)
    {
        return obj is Entity other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public static bool operator ==(Entity? left, Entity? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(Entity? left, Entity? right)
    {
        return !Equals(left, right);
    }
}