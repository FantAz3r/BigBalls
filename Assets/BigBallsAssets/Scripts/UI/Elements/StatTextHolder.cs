using System.Collections.Generic;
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

    public void RenderText (List<string> texts, bool showNextLevel = true, bool showPercent = false)
    {
        _name.text = texts[0];
        _currentValue.text = FormatValue(texts[1], showPercent);

        if (texts.Count >= 3 && showNextLevel && texts[2] != "0")
        {
            _nextLevelValue.gameObject.SetActive(true);
            _nextLevelValue.text = FormatValue(texts[2], showPercent);
            _arrow.gameObject.SetActive(true);
        }
        else
        {
            _nextLevelValue.gameObject.SetActive(false);
            _arrow.gameObject.SetActive(false);
        }
    }

    public void RenderText (ItemStat itemStat, bool showNextLevel = true)
    {
        _name.text = itemStat.Name;
        _currentValue.text = FormatValue(itemStat.Value, itemStat.IsPercent);

        if (itemStat.NextValue != 0 && showNextLevel)
        {
            _nextLevelValue.gameObject.SetActive(true);
            _nextLevelValue.text = FormatValue(itemStat.NextValue, itemStat.IsPercent);
            _arrow.gameObject.SetActive(true);
        }
        else
        {
            _nextLevelValue.gameObject.SetActive(false);
            _arrow.gameObject.SetActive(false);
        }
    }

    private string FormatValue (string value, bool showPercent)
    {
        if (float.TryParse(value, out float result))
            return FormatValue(result, showPercent);

        return value;
    }

    private string FormatValue (float value, bool isPercent)
    {
        if (isPercent)
            return $"{value * 100f:0.##}%";

        return value.ToString("0.##");
    }
}