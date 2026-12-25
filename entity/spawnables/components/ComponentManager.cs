using System.Collections.Generic;
using System.Linq;

public static class ComponentManager
{
    
    public static Component? AddComponentIfPossible(this ISpawnable spawnable, ComponentType type)
    {
        if (!type.IsApplicableTo(spawnable))
        {
            return null;
        }
        
        var createdComponent = type.CreateComponent(spawnable);
        spawnable.Node.AddChild(createdComponent);
        return createdComponent;
    }

    public static Component? GetOrAddSingleComponentIfPossible(this ISpawnable spawnable, ComponentType type)
    {
        var components = spawnable.GetComponents().Where(component => component.Type == type).ToList();
        if (components.Count == 0)
        {
            return spawnable.AddComponentIfPossible(type);
        }
        
        return components.Single();
    }
    
    public static IEnumerable<Component> GetComponents(this ISpawnable projectile)
    {
        return projectile.GetComponents<Component>();
    }
    
    public static IEnumerable<T> GetComponents<T>(this ISpawnable projectile) where T : Component
    {
        return projectile.Node.GetChildren().OfType<T>();
    }
    
    public static T GetSingleComponent<T>(this ISpawnable projectile) where T : Component
    {
        return projectile.GetComponents<T>().Single();
    }
    
    public static T? GetSingleComponentOrNull<T>(this ISpawnable projectile) where T : Component
    {
        return projectile.GetComponents<T>().SingleOrDefault();
    }

    public static bool HasComponentType(this ISpawnable spawnable, ComponentType type)
    {
        return spawnable.GetComponents().Any(component => component.Type == type);
    }

    public static void AddAutoComponents(this ISpawnable spawnable)
    {
        foreach (var type in ComponentTypeRegistry.Types)
        {
            if (type.ShouldAutoAdd(spawnable))
            {
                spawnable.AddComponentIfPossible(type);
            }
        }
    }

}