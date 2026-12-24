using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class Menu_Navigation : MonoBehaviour
{
    [SerializeField] private Menu_Screen initialScreenPrefab;
    [SerializeField] private Transform screensContainer;

    private readonly Dictionary<int, Menu_Screen> spawnedScreens = new();

    private IObjectResolver objectResolver;

    private Menu_Screen currentScreen;
    private Menu_Screen currentScreen_prefab;

    [Inject]
    public void Construct(IObjectResolver _objectResolver)
    {
        objectResolver = _objectResolver;
    }

    private void Start()
    {
        if (initialScreenPrefab != null)
        {
            OpenScreen(initialScreenPrefab);
        }
    }

    public void OpenScreen(Menu_Screen _screenPrefab)
    {
        if (_screenPrefab != null
        && currentScreen_prefab != _screenPrefab
        && currentScreen != _screenPrefab)
        {
            if (_screenPrefab.gameObject.scene.IsValid())
            {
                Debug.LogError($"[{nameof(Menu_Navigation)}] В '{nameof(OpenScreen)}' передан объект со сцены '{_screenPrefab.name}', а не префаб из Project.", _screenPrefab);
            }
            else
            {
                Menu_Screen _nextScreen = GetOrCreateScreen(_screenPrefab);

                if (currentScreen != null)
                {
                    currentScreen.gameObject.SetActive(false);
                }

                currentScreen_prefab = _screenPrefab;
                currentScreen = _nextScreen;
                currentScreen.gameObject.SetActive(true);
            }
        }
    }

    private Menu_Screen GetOrCreateScreen(Menu_Screen _screenPrefab)
    {
        int _key = _screenPrefab.GetInstanceID();

        if (!spawnedScreens.TryGetValue(_key, out Menu_Screen _instance)
            || _instance == null)
        {
            Transform _parent = screensContainer;

            if (_parent == null)
            {
                _parent = transform;
                Debug.LogWarning($"[{nameof(Menu_Navigation)}] Не назначен screensContainer — экран '{_screenPrefab.name}' создан внутри '{name}'.", this);
            }

            _instance = objectResolver.Instantiate(_screenPrefab, _parent);
            _instance.gameObject.SetActive(false);
            spawnedScreens[_key] = _instance;
        }

        return _instance;
    }
}