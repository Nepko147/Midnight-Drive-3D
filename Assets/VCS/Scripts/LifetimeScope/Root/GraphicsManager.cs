using System;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;

public class GraphicsManager : ISaveable
{
    public GraphicsManager(SaveManager _saveManager)
    {
        saveManager = _saveManager;
        CollectAvailableResolutions();
        saveManager.Register(this);
    }
    
    #region Brightness

    private static readonly int GLOBAL_BRIGHTNESS_ID = Shader.PropertyToID("_GlobalBrightness");

    private const float BRIGHTNESS_MIN = 0.3f;
    private const float BRIGHTNESS_MAX = 1.8f;

    public float BrightnessNormalized => currentData.brightness;

    public void SetBrightness(float _normalizedValue)
    {
        currentData.brightness = Mathf.Clamp01(_normalizedValue);
        ApplyBrightness();
        OnGraphicsChanged?.Invoke();
    }

    private void ApplyBrightness()
    {
        // Преобразуем 0..1 (где 0.5 середина) в диапазон 0.3..1.8 (где 0.5 -> ~1.0)
        float _shaderValue = currentData.brightness <= 0.5f
            ? Mathf.Lerp(BRIGHTNESS_MIN, 1.0f, currentData.brightness * 2f)
            : Mathf.Lerp(1.0f, BRIGHTNESS_MAX, (currentData.brightness - 0.5f) * 2f);

        Shader.SetGlobalFloat(GLOBAL_BRIGHTNESS_ID, _shaderValue);
    }

    #endregion

    #region Resolution

    private readonly List<Resolution> availableResolutions = new();
    public IReadOnlyList<Resolution> AvailableResolutions => availableResolutions;
    public int CurrentResolutionIndex { get; private set; }

    public bool IsResolutionEditable => currentData.screenModeIndex != SCREENMODE_INDEX_FULLSCREENWINDOW;

    // Собираем уникальные разрешения монитора (без дублей из-за разной герцовки)
    private void CollectAvailableResolutions()
    {
        availableResolutions.Clear();
        Resolution[] _allResolutions = Screen.resolutions;

        foreach (var _res in _allResolutions)
        {
            bool _exists = availableResolutions.Exists(_r => _r.width == _res.width && _r.height == _res.height);

            if (!_exists)
            {
                availableResolutions.Add(_res);
            }

            // Гарантируем сортировку от меньшего разрешения к большему (по ширине, затем по высоте)
            availableResolutions.Sort((_a, _b) =>
            {
                int _widthCompare = _a.width.CompareTo(_b.width);
                return _widthCompare != 0 ? _widthCompare : _a.height.CompareTo(_b.height);
            });

            // Защита для редактора или нестандартных сред, если список пуст
            if (availableResolutions.Count == 0)
            {
                availableResolutions.Add(new Resolution { width = Screen.currentResolution.width, height = Screen.currentResolution.height });
            }
        }
    }

    public void SetResolution(int _resolutionIndex)
    {
        if (_resolutionIndex >= 0 
            && _resolutionIndex < availableResolutions.Count)
        {
            CurrentResolutionIndex = _resolutionIndex;
            Resolution _res = availableResolutions[_resolutionIndex];

            currentData.resolutionWidth = _res.width;
            currentData.resolutionHeight = _res.height;

            ApplyResolution();

            saveManager.SaveGame();
            OnGraphicsChanged?.Invoke();
        }
    }

    private int FindResolutionIndex(int _width, int _height)
    {
        int _index = availableResolutions.FindIndex(r => r.width == _width && r.height == _height);
        return _index >= 0 ? _index : availableResolutions.Count - 1;
    }


    private async void ApplyResolution()
    {
        // На WebGL и мобильных устройствах системное разрешение окна не меняется
#if UNITY_STANDALONE || UNITY_EDITOR
        FullScreenMode _targetMode = currentData.screenModeIndex switch
        {
            SCREENMODE_INDEX_FULLSCREEN => FullScreenMode.ExclusiveFullScreen,
            SCREENMODE_INDEX_FULLSCREENWINDOW => FullScreenMode.FullScreenWindow,
            SCREENMODE_INDEX_WINDOWED => FullScreenMode.Windowed,
            _ => FullScreenMode.ExclusiveFullScreen
        };

        // Если выходим из ExclusiveFullScreen в Borderless — сначала возвращаем родное разрешение монитора
        if (_targetMode == FullScreenMode.FullScreenWindow)
        {
            Screen.SetResolution(currentData.resolutionWidth, currentData.resolutionHeight, FullScreenMode.ExclusiveFullScreen);
            await Task.Delay(50); // Даём Windows 50 мс на переключение видеорежима
        }

        Screen.SetResolution(currentData.resolutionWidth, currentData.resolutionHeight, _targetMode);
#endif
    }

    #endregion

    #region ScreenMode

    private const int SCREENMODE_INDEX_FULLSCREEN = 0;
    private const int SCREENMODE_INDEX_FULLSCREENWINDOW = 1;
    private const int SCREENMODE_INDEX_WINDOWED = 2;

    public int ScreenModeIndex => currentData.screenModeIndex;
    
    public void SetScreenMode(int _modeIndex)
    {
        if (currentData.screenModeIndex != _modeIndex) 
        {
            currentData.screenModeIndex = _modeIndex;
            
            // Если включили "Окно без рамок" — принудительно ставим нативное разрешение рабочего стола
            if (_modeIndex == SCREENMODE_INDEX_FULLSCREENWINDOW
                && availableResolutions.Count > 0)
            {
                int _avalibleMaxResolutionIndex = availableResolutions.Count - 1;
                Resolution _nativeRes = availableResolutions[_avalibleMaxResolutionIndex];

                currentData.resolutionWidth = _nativeRes.width;
                currentData.resolutionHeight = _nativeRes.height;
                CurrentResolutionIndex = _avalibleMaxResolutionIndex;                    
            }

            ApplyResolution();
            saveManager.SaveGame();
            OnGraphicsChanged?.Invoke();
        }
    }

    #endregion

    #region VSync

    public bool IsVSyncEnabled => currentData.vSync;

    public void SetVSync(bool _isEnabled)
    {
        if(currentData.vSync != _isEnabled)
        {
            currentData.vSync = _isEnabled;

            ApplyVSync();
            ApplyFrameRate();
            saveManager.SaveGame();
            OnGraphicsChanged?.Invoke();
        }
    }

    private void ApplyVSync()
    {
        QualitySettings.vSyncCount = currentData.vSync ? 1 : 0;
    }

    #endregion

    #region FrameRate

    public const int MIN_FPS = 1;
    public const int MAX_FPS = 360;

    public int TargetFrameRate => currentData.targetFrameRate;
    public bool IsFrameRateEditable => !currentData.vSync;

    public void SetTargetFrameRate(int _fps)
    {
        if (_fps <= 0)
        {
            // Игрок ввёл 0 или очистил поле -> снимаем лимит
            currentData.targetFrameRate = 0;
        }
        else
        {
            // Ограничиваем введённое число безопасными рамками
            currentData.targetFrameRate = Mathf.Clamp(_fps, MIN_FPS, MAX_FPS);
        }

        ApplyFrameRate();
        saveManager.SaveGame();
        OnGraphicsChanged?.Invoke();
    }

    private void ApplyFrameRate()
    {
        if (currentData.vSync)
        {
            Application.targetFrameRate = -1; // V-Sync включён -> управляет монитор
        }
        else if (currentData.targetFrameRate <= 0)
        {
            Application.targetFrameRate = MAX_FPS; // Лимит не задан -> безопасный потолок 360 FPS
        }
        else
        {
            Application.targetFrameRate = currentData.targetFrameRate; // Применяем сохранённый лимит
        }
    }

    #endregion

    #region SaveableData

    [Serializable]
    public class GraphicsSaveableData
    {
        public int resolutionWidth;
        public int resolutionHeight;
        public int screenModeIndex = SCREENMODE_INDEX_FULLSCREEN; // По умолчанию На весь экран
        public float brightness = 0.5f;
        public bool vSync = true;
        public int targetFrameRate = 60;
    }

    private const string GRAPHICS_SAVE_KEY = "graphics_settings";
    public string SaveKey => GRAPHICS_SAVE_KEY;

    public event Action OnGraphicsChanged;

    private readonly SaveManager saveManager;
    private GraphicsSaveableData currentData = new();

    public void SaveGraphicsSettings()
    {
        saveManager.SaveGame();
    }

    #endregion

    #region ISaveable

    public string CaptureState()
    {
        return JsonUtility.ToJson(currentData, true);
    }

    public void RestoreState(string _stateJson)
    {
        GraphicsSaveableData _loaded = JsonUtility.FromJson<GraphicsSaveableData>(_stateJson);

        if (_loaded != null)
        {
            currentData = _loaded;
            ApplyAllGraphicsSettings();            
        }
        else
        {
            SetDefaultState();
        }
    }

    public void SetDefaultState()
    {
        currentData = new GraphicsSaveableData
        {
            resolutionWidth = Screen.currentResolution.width,
            resolutionHeight = Screen.currentResolution.height,
            screenModeIndex = SCREENMODE_INDEX_FULLSCREEN
        };

        ApplyAllGraphicsSettings();
    }

    private void ApplyAllGraphicsSettings()
    {
        CurrentResolutionIndex = FindResolutionIndex(currentData.resolutionWidth, currentData.resolutionHeight);
        
        ApplyBrightness();
        ApplyResolution();
        ApplyVSync();
        ApplyFrameRate();

        OnGraphicsChanged?.Invoke();
    }
    #endregion
}
