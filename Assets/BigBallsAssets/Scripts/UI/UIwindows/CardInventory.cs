using System;
using System.Collections.Generic;
using System.Linq;
using BigBalls.Infrastructure.DI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using VContainer.Unity;

public class CardInventory : PopupWindow
{
    public enum SortMode
    {
        ByRarity = 0,
        ByLevel = 1,
    }

    [SerializeField] private Slot _slotPrefab;
    [SerializeField] private UIItem _itemPrefab;
    [SerializeField] private GridLayoutGroup _parent;
    [SerializeField] private TMP_Text _tipText;
    [SerializeField] private InventoryTutorial _inventoryTutorial;
    [field: SerializeField] public InventoryStatsView StatsView { get; private set; }

    private Canvas _canvas;
    private List<Slot> _slots = new();
    private WeaponRepository _weaponRepository;
    private ArmorRepository _armorRepository;
    private HelmetRepository _helmetRepository;
    private List<ICardModel> _models = new();
    private IObjectResolverProvider _objectResolverProvider;

    private Func<ICardModel, bool> _currentFilter = _ => true;
    private SortMode _currentSort = SortMode.ByRarity;

    public event Action Inited;
    public IReadOnlyList<Slot> Slots => _slots;

    [Inject]
    public void Construct (
        ArmorRepository armorRepository,
        WeaponRepository weaponRepository,
        HelmetRepository helmetRepository,
        IObjectResolverProvider objectResolverProvider)
    {
        _helmetRepository = helmetRepository;
        _weaponRepository = weaponRepository;
        _armorRepository = armorRepository;
        _objectResolverProvider = objectResolverProvider;

        _canvas = GetComponent<Canvas>();
        _models.Clear();

        List<WeaponModel> weapons = _weaponRepository.AllModels.Values.ToList();
        WeaponModel weaponModel = _weaponRepository.AllModels[ItemType.Base];
        weapons.Remove(weaponModel);

        _models.AddRange(weapons);
        _models.AddRange(_armorRepository.AllModels.Values);
        _models.AddRange(_helmetRepository.AllModels.Values);
    }

    public override void Open ()
    {
        base.Open();
        OnFilterChanged(0);
        Inited?.Invoke();
    }

    public void OnFilterChanged (int filterType)
    {
        _currentFilter = filterType switch
        {
            1 => card => card is WeaponModel,
            2 => card => card is HelmetModel,
            3 => card => card is ArmorModel,
            _ => card => card is WeaponModel || card is ArmorModel || card is HelmetModel,
        };

        ViewSlots();
    }

    public void OnFilterChanged (int filterType, int sortMode)
    {
        _currentSort = sortMode == (int) SortMode.ByLevel
            ? SortMode.ByLevel
            : SortMode.ByRarity;

        OnFilterChanged(filterType);
    }


    public void SetSortByRarity ()
    {
        _currentSort = SortMode.ByRarity;
        ViewSlots();
    }

    public void SetSortByLevel ()
    {
        _currentSort = SortMode.ByLevel;
        ViewSlots();
    }

    public void ViewAll () => ViewSlots();
    public void ViewWeapons () { _currentFilter = card => card is WeaponModel; ViewSlots(); }
    public void ViewHelmets () { _currentFilter = card => card is HelmetModel; ViewSlots(); }
    public void ViewArmors () { _currentFilter = card => card is ArmorModel; ViewSlots(); }

    private void ViewSlots ()
    {
        RemoveAllSlots();

        var ordered = GetOrderedModels();

        foreach (var card in ordered)
        {
            Slot slot = _objectResolverProvider.CurrentResolver.Instantiate(_slotPrefab, _parent.transform);
            _slots.Add(slot);
            slot.Init(CardType.Any, false);
            slot.HighliterUI.EnableRaycast();

            if (_currentFilter(card) == false)
                continue;

            if (card.IsOpen == false && card.Config.IsOpen == false)
                continue;

            if (card.HasPlayer)
                continue;

            UIItem item = _objectResolverProvider.CurrentResolver.Instantiate(_itemPrefab, slot.transform);
            item.Init(transform, _canvas);
            item.StatsButton.Init(StatsView);
            item.Render(card);
            item.HighliterUI.EnableRaycast();
            slot.PlaceItem(item);
            item.SetSourceSlot(slot);
            slot.transform.SetAsFirstSibling();
        }

        _tipText?.SetActive(_slots.Count == 0);
    }

    private List<ICardModel> GetOrderedModels ()
    {
        switch (_currentSort)
        {
            case SortMode.ByLevel:
                return _models
                    .OrderBy(card => card.Level)
                    .ThenBy(card => card.Config.Rarity)
                    .ToList();

            case SortMode.ByRarity:
            default:
                return _models
                    .OrderBy(card => card.Config.Rarity)
                    .ThenBy(card => card.Level)
                    .ToList();
        }
    }

    private void RemoveAllSlots ()
    {
        _slots.Clear();

        foreach (Transform child in _parent.transform)
        {
            Destroy(child.gameObject);
        }
    }

    public override void Close (bool foreClose = false)
    {
        base.Close(foreClose);
        StatsView.Disable();
    }
}