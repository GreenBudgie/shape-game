using System.Collections.Generic;
using System.Linq;

public partial class Shop : Node2D
{

    private const float StartRerollCost = 5; 
    private const float RerollCostIncreasePerReroll = 5; 
    private const float InflationPerLevelPercent = 100;
    private const float InvestIncomePerLevelPercent = 50;
    
    private const int NumberOfModules = 3;
    private const float DistanceBetweenFrames = 128;
    private const float DistanceBetweenModuleFrames = 64;
    private const float DistanceFromEdges = 192;
    private const float DistanceFromRightEdge = 1024;
    private const float FirstColumnWidth = 629;
    private const float ModuleFrameWidth = 524;
    private const float ModuleFrameHeightDifference = 64;
    
    private static readonly RandomNumberGenerator RandomNumberGenerator = new();
    
    private static readonly float FrameHeight = (ShapeGame.WindowSize.Y - 2 * DistanceFromEdges - DistanceBetweenFrames) / 2f;
    private static readonly float ModuleFrameHeight = FrameHeight - ModuleFrameHeightDifference;
    private static readonly float RemainingWidth = ShapeGame.WindowSize.X - FirstColumnWidth - DistanceBetweenFrames - DistanceFromEdges - DistanceFromRightEdge;
    private static readonly Vector2 RerollFramePosition = new(DistanceFromEdges, DistanceFromEdges);
    private static readonly Vector2 RerollFrameSize = new(FirstColumnWidth, FrameHeight);
    private static readonly Vector2 InvestFramePosition = new(
        DistanceFromEdges,
        RerollFramePosition.Y + RerollFrameSize.Y + DistanceBetweenFrames
    );
    private static readonly Vector2 InvestFrameSize = new(FirstColumnWidth, FrameHeight);
    private static readonly Vector2 ModuleFrameSize = new(ModuleFrameWidth, ModuleFrameHeight);
    private static readonly Vector2 CenterModuleFramePosition = new(
        FirstColumnWidth + DistanceBetweenFrames + DistanceFromEdges + RemainingWidth / 2 - ModuleFrameWidth / 2,
        DistanceFromEdges + ModuleFrameHeightDifference / 2
    );
    private static readonly Vector2 FirstModuleFramePosition = new(
        CenterModuleFramePosition.X - (DistanceBetweenModuleFrames + ModuleFrameWidth) * (NumberOfModules - 1f) / 2f,
        CenterModuleFramePosition.Y
    );

    private static readonly Vector2 FriendSpawnPosition = new(ShapeGame.WindowSize.X - DistanceFromRightEdge / 2, -256);
    private static readonly Vector2 FriendHoldPosition = new(ShapeGame.WindowSize.X - DistanceFromRightEdge / 2, 512);
    
    public static Shop Instance { get; private set; } = null!;

    public float InflationPercent = 0;
    private int _investedCrystals;

    public int InvestedCrystals
    {
        get => _investedCrystals;
        set
        {
            _investedCrystals = value;
            UpdateInvestedCrystals();
        }
    }

    private readonly List<WorldModule> _shopModules = [];
    
    private RerollButton? _rerollButton;

    private ShopFrame _rerollFrame = null!;
    private ShopFrame _investFrame = null!;
    private readonly List<ShopFrame> _moduleFrames = [];
    private readonly List<ShopFrame> _allFrames = [];
    private Friend? _friend;
    private Bank? _bank;

    private bool _isShown = false;
    private float _currentRerollCost = StartRerollCost;

    public Shop()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        _rerollFrame = ShopFrame.Create();
        _rerollFrame.GlobalPosition = RerollFramePosition;
        _rerollFrame.HeaderLabel.Text = "Reroll";
        _rerollFrame.HeaderLabel.Modulate = ColorScheme.LightBlueGreen;
        _rerollFrame.DescriptionLabel.Hide();
        _rerollFrame.SetPrice(5);
        _rerollFrame.SetOutlineColor(ColorScheme.LightBlueGreen);
        AddChild(_rerollFrame);
        _rerollFrame.SetSizeDeferred(RerollFrameSize);
        
        _investFrame = ShopFrame.Create();
        _investFrame.GlobalPosition = InvestFramePosition;
        _investFrame.HeaderLabel.Text = "Invest";
        _investFrame.HeaderLabel.Modulate = ColorScheme.Yellow;
        _investFrame.DescriptionLabel.Text = $"+{InvestIncomePerLevelPercent}% next shop";
        _investFrame.DescriptionLabel.Modulate = ColorScheme.Yellow;
        _investFrame.SetPrice(0);
        _investFrame.SetOutlineColor(ColorScheme.Yellow);
        AddChild(_investFrame);
        _investFrame.SetSizeDeferred(InvestFrameSize);

        for (var i = 0; i < NumberOfModules; i++)
        {
            var moduleFrame = ShopFrame.Create();
            moduleFrame.GlobalPosition = new Vector2(FirstModuleFramePosition.X + i * (ModuleFrameSize.X + DistanceBetweenModuleFrames), FirstModuleFramePosition.Y);
            moduleFrame.HeaderLabel.Text = "";
            moduleFrame.DescriptionLabel.Hide();
            AddChild(moduleFrame);
            moduleFrame.SetSizeDeferred(ModuleFrameSize);
            
            _moduleFrames.Add(moduleFrame);
        }
        
        _allFrames.Add(_rerollFrame);
        _allFrames.Add(_investFrame);
        _allFrames.AddRange(_moduleFrames);
        
        foreach (var frame in _allFrames)
        {
            frame.HideInstantly();
        }

        RemoveShopModules();
        GamePhaseManager.Instance.PhaseChanged += OnPhaseChanged;
    }

    private void UpdateInvestedCrystals()
    {
        _investFrame.SetPrice(InvestedCrystals);
    }

    public void Reroll()
    {
        RemoveShopModules();
        SpawnShopModules();

        _currentRerollCost += RerollCostIncreasePerReroll;
        _rerollFrame.SetPrice(GetCurrentRerollCost());
    }

    public int GetCurrentRerollCost()
    {
        return GetCostWithInflation(_currentRerollCost);
    }

    public int GetCurrentModuleTypeCost(ModuleType moduleType)
    {
        return GetCostWithInflation(moduleType.Price);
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
        if (_isShown)
        {
            return;
        }

        _isShown = true;
        
        if (LevelManager.Instance.Level?.Number != 1)
        {
            InflationPercent += InflationPerLevelPercent;
        }
        
        if (LevelManager.Instance.Level?.Number != 1)
        {
            InvestedCrystals += RoundToInt(InvestedCrystals * (InvestIncomePerLevelPercent / 100f));
        }

        _currentRerollCost = StartRerollCost;
        
        SpawnRerollButton();
        SpawnShopModules();
        SpawnFriend();
        SpawnBank();
                
        foreach (var frame in _allFrames)
        {
            frame.AnimateShow(0.25f);
        }
    }

    private void HideShop()
    {
        if (!_isShown)
        {
            return;
        }

        _isShown = false;

        RemoveRerollButton();
        RemoveShopModules();
        RemoveFriend();
        RemoveBank();
                
        foreach (var frame in _allFrames)
        {
            frame.AnimateHide(0.25f);
        }
    }

    private void SpawnRerollButton()
    {
        _rerollButton = RerollButton.Create();
        _rerollButton.GlobalPosition = _rerollFrame.GetRect().GetCenter();
        ShapeGame.Instance.AddChild(_rerollButton);
        PlayerInteractableManager.Instance.RegisterInteractable(_rerollButton);
        _rerollFrame.SetPrice(GetCurrentRerollCost());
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
        var availableModuleTypes = GetUnusedModuleTypes();
        foreach (var moduleFrame in _moduleFrames)
        {
            var module = GetRandomWeighedModuleType(availableModuleTypes);
            var shopModule = WorldModule.CreateForShop(module);
            
            shopModule.GlobalPosition = moduleFrame.GetRect().GetCenter();
            shopModule.Rotation = 0;
            
            ShapeGame.Instance.AddChild(shopModule);
            PlayerInteractableManager.Instance.RegisterInteractable(shopModule);
            shopModule.SetInShop();
            _shopModules.Add(shopModule);
        
            availableModuleTypes.Remove(module);

            var color = shopModule.Module.Type.Color;
            moduleFrame.HeaderLabel.Modulate = color;
            moduleFrame.HeaderLabel.Text = shopModule.Module.Type.Name;
            moduleFrame.SetOutlineColor(color);
            moduleFrame.SetPrice(GetCurrentModuleTypeCost(shopModule.Module.Type));
        }
    }

    private void SpawnFriend()
    {
        if (_friend != null)
        {
            return;
        }
        
        _friend = Friend.Create();
        _friend.GlobalPosition = GetRandomFriendSpawnPosition();
        ShapeGame.Instance.AddChild(_friend);
        _friend.HoldPosition(FriendHoldPosition);
    }

    private void RemoveFriend()
    {
        if (_friend == null)
        {
            return;
        }

        _friend.FlyBack(GetRandomFriendSpawnPosition());
        _friend = null;
    }

    private void SpawnBank()
    {
        if (_bank != null)
        {
            return;
        }

        _bank = Bank.Create();
        _bank.GlobalPosition = _investFrame.GetRect().GetCenter();
        ShapeGame.Instance.AddChild(_bank);
        PlayerInteractableManager.Instance.RegisterInteractable(_bank);
    }
    
    private void RemoveBank()
    {
        if (!IsInstanceValid(_bank))
        {
            return;
        }
        
        _bank.Remove();
        _bank = null;
    }

    private Vector2 GetRandomFriendSpawnPosition()
    {
        return FriendSpawnPosition + RandomUtils.RandomPointInRadius(128);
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