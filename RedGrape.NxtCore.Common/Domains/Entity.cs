using RedGrape.NxtCore.Common.Exceptions;
using static RedGrape.NxtCore.Common.Exceptions.RgThrow;

namespace RedGrape.NxtCore.Common.Domains;

public class Entity : IEntity , IEquatable<Entity>
{

    public Entity(IKey? id)
    {
        if (id is null)  
            RgThrow.Nullable.IsNull(nameof(id), id); 
        
        Id = id;
    }
    
    public IKey Id { get; } 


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