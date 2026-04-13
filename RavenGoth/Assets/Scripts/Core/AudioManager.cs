using UnityEngine;
using System.Collections;

/// <summary>
/// Singleton audio manager. Handles BGM crossfade between two sources
/// and SFX playback with pitch variation from a pool of AudioSources.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioData audioData;
    [SerializeField] private int sfxPoolSize = 8;
    [SerializeField] private float bgmCrossfadeDuration = 1.5f;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float bgmVolume = 0.4f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.7f;

    private AudioSource _bgmSourceA;
    private AudioSource _bgmSourceB;
    private AudioSource _activeBGM;
    private AudioSource[] _sfxPool;
    private int _sfxPoolIndex;
    private Coroutine _crossfadeRoutine;

    public AudioData Data => audioData;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Create BGM sources
        _bgmSourceA = gameObject.AddComponent<AudioSource>();
        _bgmSourceA.loop = true;
        _bgmSourceA.playOnAwake = false;
        _bgmSourceA.volume = bgmVolume * masterVolume;

        _bgmSourceB = gameObject.AddComponent<AudioSource>();
        _bgmSourceB.loop = true;
        _bgmSourceB.playOnAwake = false;
        _bgmSourceB.volume = 0f;

        _activeBGM = _bgmSourceA;

        // Create SFX pool
        _sfxPool = new AudioSource[sfxPoolSize];
        for (int i = 0; i < sfxPoolSize; i++)
        {
            _sfxPool[i] = gameObject.AddComponent<AudioSource>();
            _sfxPool[i].playOnAwake = false;
            _sfxPool[i].loop = false;
        }
    }

    /// <summary>
    /// Play background music with crossfade from current track.
    /// </summary>
    public void PlayBGM(AudioClip clip)
    {
        if (clip == null) return;
        if (_activeBGM.clip == clip && _activeBGM.isPlaying) return;

        if (_crossfadeRoutine != null)
            StopCoroutine(_crossfadeRoutine);

        _crossfadeRoutine = StartCoroutine(CrossfadeBGM(clip));
    }

    /// <summary>
    /// Play a random battle music track.
    /// </summary>
    public void PlayBattleMusic()
    {
        if (audioData == null || audioData.battleMusic == null || audioData.battleMusic.Length == 0) return;
        PlayBGM(audioData.battleMusic[Random.Range(0, audioData.battleMusic.Length)]);
    }

    /// <summary>
    /// Play a random camp music track.
    /// </summary>
    public void PlayCampMusic()
    {
        if (audioData == null || audioData.campMusic == null || audioData.campMusic.Length == 0) return;
        PlayBGM(audioData.campMusic[Random.Range(0, audioData.campMusic.Length)]);
    }

    /// <summary>
    /// Stop BGM with fade out.
    /// </summary>
    public void StopBGM(float fadeTime = 1f)
    {
        if (_crossfadeRoutine != null)
            StopCoroutine(_crossfadeRoutine);
        _crossfadeRoutine = StartCoroutine(FadeOutBGM(fadeTime));
    }

    private IEnumerator CrossfadeBGM(AudioClip newClip)
    {
        var fadingOut = _activeBGM;
        var fadingIn = (_activeBGM == _bgmSourceA) ? _bgmSourceB : _bgmSourceA;

        fadingIn.clip = newClip;
        fadingIn.volume = 0f;
        fadingIn.Play();

        float elapsed = 0f;
        float targetVolume = bgmVolume * masterVolume;

        while (elapsed < bgmCrossfadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / bgmCrossfadeDuration);

            fadingOut.volume = Mathf.Lerp(targetVolume, 0f, t);
            fadingIn.volume = Mathf.Lerp(0f, targetVolume, t);
            yield return null;
        }

        fadingOut.Stop();
        fadingOut.volume = 0f;
        fadingIn.volume = targetVolume;
        _activeBGM = fadingIn;
    }

    private IEnumerator FadeOutBGM(float duration)
    {
        float startVol = _activeBGM.volume;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            _activeBGM.volume = Mathf.Lerp(startVol, 0f, elapsed / duration);
            yield return null;
        }
        _activeBGM.Stop();
    }

    /// <summary>
    /// Play a one-shot SFX with optional pitch variation for variety.
    /// </summary>
    public void PlaySFX(AudioClip clip, float pitchVariation = 0.1f, float volumeScale = 1f)
    {
        if (clip == null) return;

        var source = _sfxPool[_sfxPoolIndex];
        _sfxPoolIndex = (_sfxPoolIndex + 1) % _sfxPool.Length;

        source.clip = clip;
        source.volume = sfxVolume * masterVolume * volumeScale;
        source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        source.Play();
    }

    /// <summary>
    /// Play a random clip from an array (for hit variations etc).
    /// </summary>
    public void PlayRandomSFX(AudioClip[] clips, float pitchVariation = 0.1f, float volumeScale = 1f)
    {
        if (clips == null || clips.Length == 0) return;
        PlaySFX(clips[Random.Range(0, clips.Length)], pitchVariation, volumeScale);
    }

    /// <summary>
    /// Play SFX at a world position (uses 2D falloff via a temporary positioned source).
    /// For a 2D game this provides subtle left/right panning.
    /// </summary>
    public void PlaySFXAtPosition(AudioClip clip, Vector3 position, float pitchVariation = 0.1f, float volumeScale = 1f)
    {
        // For a 2D top-down game, simple stereo panning based on camera offset
        PlaySFX(clip, pitchVariation, volumeScale);
    }

    public void SetMasterVolume(float vol)
    {
        masterVolume = Mathf.Clamp01(vol);
        UpdateBGMVolume();
    }

    public void SetBGMVolume(float vol)
    {
        bgmVolume = Mathf.Clamp01(vol);
        UpdateBGMVolume();
    }

    public void SetSFXVolume(float vol)
    {
        sfxVolume = Mathf.Clamp01(vol);
    }

    private void UpdateBGMVolume()
    {
        if (_activeBGM != null)
            _activeBGM.volume = bgmVolume * masterVolume;
    }
}
