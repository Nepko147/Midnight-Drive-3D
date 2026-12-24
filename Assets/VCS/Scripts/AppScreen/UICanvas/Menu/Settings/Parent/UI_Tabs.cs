using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using VContainer;

public class UI_Tabs : MonoBehaviour
{
    [Serializable]
    public struct TabBinding
    {
        public UI_Button button;
        public Menu_Screen targetScreenPrefab;
    }

    [SerializeField] private TabBinding[] tabs;

    private readonly List<(UI_Button button, UnityAction callback)> activeListeners = new();
    private Menu_Navigation navigation;

    [Inject]
    public void Construct(Menu_Navigation _navigation)
    {
        navigation = _navigation;
    }

    private void OnEnable()
    {
        BindTabs();
    }

    private void OnDisable()
    {
        UnbindTabs();
    }

    private void BindTabs()
    {
        activeListeners.Clear();

        if (tabs != null)
        {
            foreach (var _tab in tabs)
            {
                if (_tab.button != null && _tab.targetScreenPrefab != null)
                {
                    Menu_Screen _target = _tab.targetScreenPrefab;
                    UnityAction _callback = () => navigation?.OpenScreen(_target);

                    _tab.button.AddListener(_callback);
                    activeListeners.Add((_tab.button, _callback));
                }
            }
        }
    }

    private void UnbindTabs()
    {
        foreach (var _entry in activeListeners)
        {
            _entry.button?.RemoveListener(_entry.callback);
        }

        activeListeners.Clear();
    }
}
