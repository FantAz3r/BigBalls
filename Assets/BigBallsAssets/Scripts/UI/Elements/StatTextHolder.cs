using BigBalls.GameplayObjects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatTextHolder : MonoBehaviour
{
    [SerializeField] private TMP_Text _name;
    [SerializeField] private TMP_Text _currentValue;
    [SerializeField] private TMP_Text _nextLevelValue;
    [SerializeField] private Image _arrow;

    private void OnEnable ()
    {
        transform.localScale = Vector3.one;
    }

    public void RenderText (ItemStat itemStat, bool nextLevel = true)
    {
        _name.text = itemStat.Name;
        _currentValue.text = FormatValue(itemStat.Value, itemStat.IsPercent);

        bool showNextLevel = itemStat.NextValue != 0 && nextLevel;

        _nextLevelValue.SetActive(showNextLevel);
        _arrow.SetActive(showNextLevel);

        if (showNextLevel)
            _nextLevelValue.text = FormatValue(itemStat.NextValue, itemStat.IsPercent);

    }

    private string FormatValue (float value, bool isPercent)
    {
        if (isPercent)
            return $"{value * 100f:0.##}%";

        return value.ToString("0.##");
    }
}