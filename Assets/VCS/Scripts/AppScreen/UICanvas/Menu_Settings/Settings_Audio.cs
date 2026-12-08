using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class Settings_Audio : MonoBehaviour
{
    [Header("Channel Settings")]
    [SerializeField] private AudioChannelType audioChannelType; // Указываем тип в инспекторе (Master, Music или SFX)

    [Header("UI Links")]

    [SerializeField] private UI_Button muteButton; // <-- Обычный UI_Button!
    [SerializeField] private Image muteIconImage;
    [SerializeField] private Sprite muteSprite;
    [SerializeField] private UI_FillSpriteVisualizer buttonFillVisualizer;
    [SerializeField] private Audio_Slider volumeSlider;
    
    private AudioManager audioManager; // Кэшированная ссылка AudioManager
    // В Unity при уничтожении сцены синглтон может очиститься раньше,
    // чем вызовется OnDisable обычного UI-элемента.
    // Из-за этого отписка (AudioManager.SingleOnScene -= ...) может не сработать.
    // Из-за чего, в свою очередь возможна утечка памяти.
    // Решение: Кэшировать ссылку на менеджер при подписке.

    //private bool isSubscribed = false;

    [Inject]
    public void Construct(AudioManager _audioManager)
    {
        audioManager = _audioManager;
    }

    private void OnEnable()
    {
        // Подписываемся на события UI
        if (muteButton != null) 
        { 
            muteButton.AddListener(OnMuteClicked);
        } 

        if (volumeSlider != null) 
        { 
            volumeSlider.OnValueChanged += OnSliderChanged;
            volumeSlider.OnInteractionEnded += OnSliderDragEnded;
        }

        // Подписаться на менеджер
        TrySubscribeToManager();
    }

    private void Start()
    {
        // Гарантированная подписка при запуске
        TrySubscribeToManager();
    }

    private void OnDisable()
    {
        // Отписываемся, чтобы избежать утечек памяти!
        if (muteButton != null) 
        {
            muteButton.RemoveListener(OnMuteClicked);
        }

        if (volumeSlider != null) 
        {
            volumeSlider.OnValueChanged -= OnSliderChanged;
            volumeSlider.OnInteractionEnded -= OnSliderDragEnded;
        } 

        if (audioManager != null)
        {
            audioManager.OnAudioSettingsChanged -= OnManagerAudioSettingsChanged;
        }
    }

    private void TrySubscribeToManager()
    {
        // Подписывыемся на менеджер, только если он существует и если еще не подписались
        if (audioManager != null)
        {
            audioManager.OnAudioSettingsChanged += OnManagerAudioSettingsChanged;
            
            var _audioChannel = audioManager.GetChannel(audioChannelType);

            if (_audioChannel != null)
            {
                // Синхронизируем UI с актуальными данными из менеджера
                UpdateUI(_audioChannel.CurrentVolume, _audioChannel.IsMuted);
            }
        } 
    }

    private void OnSliderChanged(float _value) => audioManager?.SetVolumeFromUI(audioChannelType, _value);
    
    private void OnMuteClicked() => audioManager?.ToggleMuteFromUI(audioChannelType);

    private void OnSliderDragEnded() => audioManager?.SaveAudioSettings();

    private void OnManagerAudioSettingsChanged(AudioChannelType _targetAudioChannel, float _volume, bool _isMuted)
    {
        if (_targetAudioChannel == audioChannelType)
        {
            UpdateUI(_volume, _isMuted);
        }
    }

    private void UpdateUI(float _volume, bool _isMuted)
    {
        if (muteIconImage != null)
        {
            if (_isMuted)
            {
                muteIconImage.sprite = muteSprite;
            }
            else
            {
                buttonFillVisualizer?.UpdateVisual(_volume);
            }
        }

        if (volumeSlider != null)
        {
            volumeSlider.Value = _isMuted ? 0f : _volume;
        }
    }
}
