using System.Collections.Generic;
using System.Linq;

public partial class Shop : Node2D
{
    private const int NumberOfModules = 3;
    private const float InflationPerLevelPercent = 25;
    
    private static readonly RandomNumberGenerator RandomNumberGenerator = new();
    private static readonly Vector2 RerollFramePosition = new(192, 192);
    private static readonly Vector2 RerollFrameSize = new(629, 824);
    private static readonly Vector2 CenterModuleSpawnPosition = new(1504, 603);
    public static Shop Instance { get; private set; } = null!;

    public float InflationPercent = 0;

    private readonly List<WorldModule> _shopModules = [];
    
    private RerollButton? _rerollButton;

    private ShopFrame _rerollFrame = null!;
    private ShopFrame _investFrame = null!;
    private List<ShopFrame> _moduleFrames = null!;

    public Shop()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        _rerollFrame = ShopFrame.Create();
        _rerollFrame.GlobalPosition = RerollFramePosition;
        _rerollFrame.HeaderLabel.Text = "Reroll";
        _rerollFrame.DescriptionLabel.Hide();
        _rerollFrame.SetPrice(5);
        _rerollFrame.SetOutlineColor(ColorScheme.LightBlueGreen);
        AddChild(_rerollFrame);
        _rerollFrame.SetSizeDeferred(RerollFrameSize);
        
        // _frames = GetChildren().OfType<ShopFrame>().ToList();
        // foreach (var frame in _frames)
        // {
        //     frame.HideInstantly();
        // }
        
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
        
        // foreach (var frame in _frames)
        // {
        //     frame.AnimateShow(0.25f);
        // }
        //
        SpawnRerollButton();
        SpawnShopModules();
    }

    private void HideShop()
    {
        // foreach (var frame in _frames)
        // {
        //     frame.AnimateHide(0.25f);
        // }
        RemoveRerollButton();
        RemoveShopModules();
    }

    private void SpawnRerollButton()
    {
        _rerollButton = RerollButton.Create();
        // _rerollButton.GlobalPosition = RerollButtonSpawnPosition;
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
        const float moduleGap = 512f;
        const float halfNumberOfModules = (NumberOfModules - 1f) / 2f;
        var firstModulePositionX = CenterModuleSpawnPosition.X - moduleGap * halfNumberOfModules;
        
        var availableModuleTypes = GetUnusedModuleTypes();
        for (var i = 0; i < NumberOfModules; i++)
        {
            var module = GetRandomWeighedModuleType(availableModuleTypes);
            var shopModule = WorldModule.CreateForShop(module);
            
            shopModule.GlobalPosition = new Vector2(firstModulePositionX + i * moduleGap, CenterModuleSpawnPosition.Y);
            shopModule.Rotation = 0;
            
            ShapeGame.Instance.AddChild(shopModule);
            PlayerInteractableManager.Instance.RegisterInteractable(shopModule);
            shopModule.SetInShop();
            _shopModules.Add(shopModule);

            availableModuleTypes.Remove(module);
        }
    }

    private void RemoveShopModules()
    {
        foreach (var module in _shopModules)
        {
            module.Remove();
        }
    }

    /// <summary>
    /// Returns module types that are not present in player's inventory yet. If there is less than 3 modules available,
    /// returns every available module type.
    /// </summary>
    private List<ModuleType> GetUnusedModuleTypes()
    {
        var usedTypes = InventoryManager.Instance.GetModules().Select(module => module.Module.Type);
        var unusedTypes = ModuleTypeRegistry.Types.Except(usedTypes).ToList();

        if (unusedTypes.Count < NumberOfModules)
        {
            return ModuleTypeRegistry.Types.ToList();
        }

        return unusedTypes;
    }

    private ModuleType GetRandomWeighedModuleType(List<ModuleType> types)
    {
        var weights = types.Select(type => (float)type.Rarity.Weight).ToArray();
        var randomWeightedIndex = (int)RandomNumberGenerator.RandWeighted(weights);
        return types[randomWeightedIndex];
    }
}