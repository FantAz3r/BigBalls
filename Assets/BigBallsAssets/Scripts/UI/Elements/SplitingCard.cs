using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SplitingCard : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text _count;

    public void RenderReward (Sprite icon, int amount = 0)
    {
        _image.sprite = icon;

        _count.SetActive(amount > 0);

        if (amount > 0)
            _count.text = $"{amount}$";
    }
}
