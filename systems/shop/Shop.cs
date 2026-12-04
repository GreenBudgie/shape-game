using System.Collections.Generic;
using System.Linq;

public partial class Shop : Node2D
{
    private const int NumberOfModules = 3;
    
    public static Shop Instance { get; private set; } = null!;

    private readonly List<WorldModule> _shopModules = [];
    
    private ShopBackground _background = null!;

    public Shop()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        _background = GetNode<ShopBackground>("ShopBackground");
        
        RemoveShopModules();
        GamePhaseManager.Instance.PhaseChanged += OnPhaseChanged;
    }

    private void OnPhaseChanged(GamePhase phase)
    {
        if (phase == GamePhase.Shop)
        {
            ShowShop();
        }
        else
        {
            HideShop();
        }
    }

    private void ShowShop()
    {
        _background.ShowBackground();
        _background.Shown += SpawnShopModules;
    }

    private void HideShop()
    {
        _background.Shown -= SpawnShopModules;
        _background.HideBackground();
        RemoveShopModules();
    }

    private void SpawnShopModules()
    {
        const float moduleGap = 500f;
        const float halfNumberOfModules = (NumberOfModules - 1f) / 2f;
        var firstModulePositionX = ShapeGame.Center.X - moduleGap * halfNumberOfModules;
        
        var allModulesCopy = ModuleTypeRegistry.Types.ToList();
        for (var i = 0; i < NumberOfModules; i++)
        {
            var module = allModulesCopy.GetRandom();
            var shopModule = WorldModule.CreateForShop(module);
            
            shopModule.GlobalPosition = new Vector2(firstModulePositionX + i * moduleGap, ShapeGame.Center.Y);
            shopModule.Rotation = 0;
            
            ShapeGame.Instance.AddChild(shopModule);
            PlayerInteractableManager.Instance.RegisterInteractable(shopModule);
            shopModule.SetInShop();
            _shopModules.Add(shopModule);

            allModulesCopy.Remove(module);
        }
    }

    private void RemoveShopModules()
    {
        foreach (var module in _shopModules)
        {
            module.Remove();
        }
    }
}