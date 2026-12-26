using System.Collections.Generic;
using System.Linq;

public partial class EntityManager : Node
{
    
    private static readonly StringName AliveEntitiesGroup = "alive_entities";

    public static EntityManager Instance { get; private set; } = null!;
    
    /// <summary>
    /// Emitted after an entity has been removed/destroyed. At this point, the enemy may still be on screen and in the
    /// process of removal/destruction, but it's not present in alive_entities group.
    ///
    /// If entity was destroyed and then removed, this signal will only be fired once on destruction.
    /// </summary>
    [Signal]
    public delegate void EntityRemovedEventHandler(Entity entity);
    
    [Signal]
    public delegate void EntityHealthChangedEventHandler(EntityHealthChangedEventData eventData);

    public EntityManager()
    {
        Instance = this;
    }

    public void RegisterEntity(Entity entity)
    {
        entity.AddToGroup(AliveEntitiesGroup);
    }

    public void OnEntityRemoved(Entity entity)
    {
        entity.RemoveFromGroup(AliveEntitiesGroup);
        EmitSignalEntityRemoved(entity);
    }
    
    public void OnEntityHealthChanged(Entity entity, EntityHealthChangedEventData eventData)
    {
        EmitSignalEntityHealthChanged(eventData);
    }

    public IEnumerable<Entity> GetAliveEntities()
    {
        return GetTree().GetNodesInGroup(AliveEntitiesGroup).Cast<Entity>();
    }
    
    public IEnumerable<Entity> GetAliveEntitiesExceptPlayer()
    {
        var player = Player.FindPlayer();
        if (player == null)
        {
            return GetAliveEntities();
        }

        return GetAliveEntities().Except([player]);
    }
    
    public IEnumerable<T> GetAliveEntities<T>() where T : Entity
    {
        return GetTree().GetNodesInGroup(AliveEntitiesGroup).OfType<T>();
    }
    
}