using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopTabsView : MonoBehaviour
{
    [Serializable]
    public class TabEntry
    {
        public ShopTab Tab;
        public Button Button;
        public GameObject ActiveHighlight;   // подсветка выбранной вкладки
        public GameObject LockedOverlay;      // опционально: «недоступно»
    }

    [SerializeField] private List<TabEntry> _tabs = new();
    [SerializeField] private ShopTab _defaultTab = ShopTab.Equipments;

    private readonly Dictionary<ShopTab, TabEntry> _map = new();
    private ShopTab _current;

    public ShopTab Current => _current;

    public event Action<ShopTab> OnTabChanged;

    // ---------- INIT ----------

    private void Awake ()
    {
        _map.Clear();

        foreach (var entry in _tabs)
        {
            if (entry == null || entry.Button == null) continue;

            var captured = entry.Tab; // локальная копия, чтобы не захватить переменную цикла
            entry.Button.onClick.AddListener(() => Select(captured));

            _map[entry.Tab] = entry;
        }
    }

    public void Init (ShopTab initial)
    {
        Select(initial);
    }

    private void OnDestroy ()
    {
        foreach (var entry in _tabs)
        {
            if (entry?.Button == null) continue;
            entry.Button.onClick.RemoveAllListeners();
        }
    }

    // ---------- SELECT ----------

    public void Select (ShopTab tab)
    {
        if (!_map.ContainsKey(tab))
        {
            Debug.LogWarning($"[ShopTabsView] Нет вкладки {tab}");
            return;
        }

        _current = tab;

        foreach (var kvp in _map)
        {
            bool isActive = kvp.Key == tab;

            if (kvp.Value.ActiveHighlight != null)
                kvp.Value.ActiveHighlight.SetActive(isActive);

            // Визуально «активная» кнопка может быть некликабельной,
            // но чаще оставляют кликабельной — настраивай под дизайн.
            kvp.Value.Button.interactable = true;
        }

        OnTabChanged?.Invoke(tab);
    }

    // ---------- LOCK / UNLOCK (опционально) ----------

    public void SetLocked (ShopTab tab, bool locked)
    {
        if (!_map.TryGetValue(tab, out var entry)) return;
        if (entry.LockedOverlay != null) entry.LockedOverlay.SetActive(locked);

        // Заблокированную вкладку нельзя выбрать
        entry.Button.interactable = !locked;
    }
}