using AYellowpaper.SerializedCollections;
using BigBalls.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatsSlot : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private Image _slotImage;
    [SerializeField] private TMP_Text _level;
    [SerializeField] private TMP_Text _unlockLevel;
    [SerializeField] private SerializedDictionary<Rarity, Sprite> _sprites = new();
    [SerializeField] private Color _lockedColor = Color.black;

    public void RenderSlots (ICardModel cardModel, ICardModel itemModel, bool unlocked, int unlockLevel)
    {
        _image.sprite = cardModel.Config.Icon;
        _slotImage.sprite = _sprites[cardModel.Config.Rarity];
        _image.color = unlocked ? Color.white : _lockedColor;
        _level.SetActive(unlocked);
        _unlockLevel.SetActive(unlocked == false);

        if (unlocked)
        {
            _level.text = $"{TextLocalizator.LVL}.{cardModel.NoneGameLevel + itemModel.NoneGameLevel}";
        }
        else
        {
            _unlockLevel.text = $"{TextLocalizator.LVL}.{unlockLevel}";
        }
    }
}