using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatsSlot : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private Image _slotImage;
    [SerializeField] private TMP_Text _level;
    [SerializeField] private SerializedDictionary<Rarity, Sprite> _sprites = new SerializedDictionary<Rarity, Sprite>();

    public void RenderSlots(ICardModel cardModel, ICardModel itemModel)
    {
        _image.sprite = cardModel.Config.Icon;
        _slotImage.sprite = _sprites[cardModel.Config.Rarity];
        _level.text = (cardModel.NoneGameLevel + itemModel.NoneGameLevel).ToString();
    }
}
