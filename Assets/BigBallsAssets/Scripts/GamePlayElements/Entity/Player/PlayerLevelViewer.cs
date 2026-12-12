using TMPro;
using UnityEngine;
using VContainer;

public class PlayerLevelViewer : MonoBehaviour
{
    [SerializeField] private TMP_Text _valueText;

    private IPlayerExperience _experience;
    private int _currentValue = 1;

    [Inject]
    public void Condtruct (IPlayerExperience experience)
    {
        _experience = experience;
        _valueText.text = _currentValue.ToString();
    }

    private void OnEnable ()
    {
        if (_experience != null)
            _experience.LevelUpped += ShowValue;
    }

    private void OnDisable ()
    {
        if (_experience != null)
            _experience.LevelUpped -= ShowValue;
    }

    private void ShowValue ()
    {
        _currentValue++;
        _valueText.text = _currentValue.ToString();
    }
}
