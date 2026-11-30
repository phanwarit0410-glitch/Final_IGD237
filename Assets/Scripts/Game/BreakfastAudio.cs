using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class BreakfastAudio : MonoBehaviour
{
    private const string ClipFolder = "EggBreakfastAudio/";
    private const string MusicKey = "EggBreakfast.Audio.Music";
    private const string EffectsKey = "EggBreakfast.Audio.Effects";

    public static BreakfastAudio Instance { get; private set; }
    public float MusicVolume => music.volume;
    public float EffectsVolume => effects.volume;

    private AudioSource music;
    private AudioSource effects;
    [SerializeField] private AudioClip buttonSound;
    [SerializeField] private AudioClip correctSound;
    [SerializeField] private AudioClip wrongSound;
    [SerializeField] private AudioClip resultSound;
    private readonly HashSet<Button> wiredButtons = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void EnsureRunning()
    {
        if (Instance != null) return;

        var audio = new GameObject("Breakfast Audio");
        audio.AddComponent<BreakfastAudio>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        music = CreateSource();
        effects = CreateSource();
        music.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, 0.55f));
        effects.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(EffectsKey, 0.8f));
        music.clip = Resources.Load<AudioClip>(ClipFolder + "MorningKitchen");
        music.loop = true;
        buttonSound = Resources.Load<AudioClip>(ClipFolder + "Button");
        correctSound = Resources.Load<AudioClip>(ClipFolder + "OrderCorrect");
        wrongSound = Resources.Load<AudioClip>(ClipFolder + "OrderWrong");
        resultSound = Resources.Load<AudioClip>(ClipFolder + "RoundResult");
        if (music.clip != null) music.Play();
    }

    private void Start()
    {
        RegisterButtons();
        StartCoroutine(RegisterAfterSceneStart());
    }

    private AudioSource CreateSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.ignoreListenerPause = true;
        return source;
    }

    private void OnEnable()
    {
        if (Instance == null) Instance = this;
        if (Instance != this) return;

        if (music == null || effects == null)
        {
            var sources = GetComponents<AudioSource>();
            if (sources.Length != 2) return;
            music = sources[0];
            effects = sources[1];
        }

        StartCoroutine(RegisterAfterSceneStart());
        SceneManager.sceneLoaded += OnSceneLoaded;
        GameEvents.OnFoodServed += OnFoodServed;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        GameEvents.OnFoodServed -= OnFoodServed;
        foreach (Button button in wiredButtons)
            if (button != null) button.onClick.RemoveListener(PlayButton);
        wiredButtons.Clear();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        wiredButtons.RemoveWhere(button => button == null);
        RegisterButtons();
        StartCoroutine(RegisterAfterSceneStart());
    }

    private IEnumerator RegisterAfterSceneStart()
    {
        yield return null;
        RegisterButtons();
    }

    private void RegisterButtons()
    {
        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include))
            if (wiredButtons.Add(button)) button.onClick.AddListener(PlayButton);
    }

    public void SetMusicVolume(float value)
    {
        music.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MusicKey, music.volume);
    }

    public void SetEffectsVolume(float value)
    {
        effects.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(EffectsKey, effects.volume);
    }

    public void SaveVolumes() => PlayerPrefs.Save();

    private void OnApplicationPause(bool paused)
    {
        if (paused) SaveVolumes();
    }

    private void OnApplicationQuit() => SaveVolumes();

    private void PlayButton() => PlayEffect(buttonSound, 0.50f);

    private void OnFoodServed(bool correct, RecipeData recipe, int payment) =>
        PlayEffect(correct ? correctSound : wrongSound, 0.90f);

    public void PlayRoundResult() => PlayEffect(resultSound, 1f);

    private void PlayEffect(AudioClip clip, float volume)
    {
        if (clip != null && effects.volume > 0f)
            effects.PlayOneShot(clip, volume);
    }
}
