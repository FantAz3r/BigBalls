using System.Collections.Generic;
using UnityEngine;
using VContainer;

public class InventoryTip : MonoBehaviour
{
    [SerializeField] private RectTransform _exclamationMark;

    private ArmorRepository _armorRepository;
    private WeaponRepository _weaponRepository;
    private HelmetRepository _helmetRepository;
    private GlobalWallet _globalWallet;

    [Inject]
    public void Construct(ArmorRepository armorRepository, WeaponRepository weaponRepository, HelmetRepository helmetRepository, GlobalWallet globalWallet)
    {
        _armorRepository = armorRepository;
        _weaponRepository = weaponRepository;
        _helmetRepository = helmetRepository;
        _globalWallet = globalWallet;
    }

    private void OnEnable()
    {
        _exclamationMark.Disable();

        if (_globalWallet == null)
            return;

        List<ICardModel> models = new List<ICardModel>();
        models.AddRange(_weaponRepository.AllModels.Values);
        models.Remove(_weaponRepository.AllModels[ItemType.Base]);
        models.AddRange(_armorRepository.AllModels.Values);
        models.AddRange(_helmetRepository.AllModels.Values);

        foreach (var model in models)
        {
            if (model.ItemEXP >= model.EXPForNextLevel && model.IsOpen && model.NoneGameLevel < model.MaxNoneGameLevel)
            {
                _exclamationMark.Enable();
                return;
            }
        }
    }
}
