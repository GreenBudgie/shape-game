using System.Collections.Generic;
using System.Linq;

public partial class Shop : Node2D
{
    private const int NumberOfModules = 3;
    private const float InflationPerLevelPercent = 25;
    
    public static Shop Instance { get; private set; } = null!;

    public float InflationPercent = 0;

    private readonly List<WorldModule> _shopModules = [];
    private readonly Vector2 _rerollButtonSpawnPosition = new(532, 1081);
    
    private RerollButton? _rerollButton;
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

    public void Reroll()
    {
        RemoveShopModules();
        SpawnShopModules();
    }

    public int GetCostWithInflation(float cost)
    {
        return RoundToInt(cost * (1 + InflationPercent / 100f));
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
        if (LevelManager.Instance.Level?.Number != 1)
        {
            InflationPercent += InflationPerLevelPercent;
        }
        
        _background.ShowBackground();
        _background.Shown += OnBackgroundFullyShown;
    }

    private void HideShop()
    {
        _background.Shown -= OnBackgroundFullyShown;
        _background.HideBackground();
        RemoveRerollButton();
        RemoveShopModules();
    }

    private void OnBackgroundFullyShown()
    {
        SpawnRerollButton();
        SpawnShopModules();
    }

    private void SpawnRerollButton()
    {
        _rerollButton = RerollButton.Create();
        _rerollButton.GlobalPosition = _rerollButtonSpawnPosition;
        ShapeGame.Instance.AddChild(_rerollButton);
        PlayerInteractableManager.Instance.RegisterInteractable(_rerollButton);
    }

    private void RemoveRerollButton()
    {
        if (!IsInstanceValid(_rerollButton))
        {
            _rerollButton = null;
            return;
        }
        
        _rerollButton.Remove();
        _rerollButton = null;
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