using System.Collections;
using UnityEngine;

// Sons e efeitos temporários do protótipo. Os sons são sintetizados em memória.
public class GameFeel : MonoBehaviour
{
    private static GameFeel instance;

    private AudioSource audioSource;
    private AudioSource musicSource;
    private AudioClip jumpClip;
    private AudioClip landClip;
    private AudioClip hitClip;
    private AudioClip milestoneClip;
    private AudioClip buttonClip;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance()
    {
        instance = null;
    }

    public static void Initialize()
    {
        if (instance != null) return;

        var gameObject = new GameObject("GameFeel");
        instance = gameObject.AddComponent<GameFeel>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = 0.65f;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = 0.12f;
        musicSource.clip = CreateMusic();

        jumpClip = CreateTone("Jump", 540f, 820f, 0.1f);
        landClip = CreateTone("Land", 180f, 110f, 0.07f);
        hitClip = CreateTone("Hit", 190f, 55f, 0.25f);
        milestoneClip = CreateTone("Milestone", 720f, 1080f, 0.18f);
        buttonClip = CreateTone("Button", 460f, 620f, 0.045f);
    }

    private void Update()
    {
        bool playing = GameManager.Instance != null && GameManager.Instance.State == GameState.Playing;
        if (playing && !musicSource.isPlaying) musicSource.Play();
        else if (!playing && musicSource.isPlaying) musicSource.Pause();
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;

        Destroy(jumpClip);
        Destroy(landClip);
        Destroy(hitClip);
        Destroy(milestoneClip);
        Destroy(buttonClip);
        Destroy(musicSource != null ? musicSource.clip : null);
    }

    public static void PlayJump() => Play(instance != null ? instance.jumpClip : null);
    public static void PlayLand() => Play(instance != null ? instance.landClip : null);
    public static void PlayMilestone() => Play(instance != null ? instance.milestoneClip : null);
    public static void PlayButton() => Play(instance != null ? instance.buttonClip : null);

    public static void PlayCrash(Camera gameCamera)
    {
        if (instance == null) return;
        Play(instance.hitClip);
        if (gameCamera != null) instance.StartCoroutine(instance.CrashEffect(gameCamera));
    }

    public static void EmitLandingDust(Vector3 position)
    {
        var dust = new GameObject("Landing Dust");
        dust.transform.position = position;

        ParticleSystem particles = dust.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = particles.main;
        main.playOnAwake = false;
        main.duration = 0.25f;
        main.loop = false;
        main.startLifetime = 0.24f;
        main.startSpeed = 1.25f;
        main.startSize = 0.09f;
        main.startColor = RuntimePresentation.ColorFromHex("#E8D7B5");
        main.maxParticles = 8;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 6) });

        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.16f;

        particles.Play();
        Destroy(dust, 0.8f);
    }

    private static void Play(AudioClip clip)
    {
        if (instance != null && clip != null) instance.audioSource.PlayOneShot(clip);
    }

    private IEnumerator CrashEffect(Camera gameCamera)
    {
        Transform cameraTransform = gameCamera.transform;
        Vector3 originalPosition = cameraTransform.localPosition;
        Color originalColor = gameCamera.backgroundColor;
        gameCamera.backgroundColor = RuntimePresentation.ColorFromHex("#FFF0D0");

        float elapsed = 0f;
        const float duration = 0.18f;
        while (elapsed < duration)
        {
            Vector2 shake = Random.insideUnitCircle * 0.09f;
            cameraTransform.localPosition = originalPosition + new Vector3(shake.x, shake.y, 0f);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        cameraTransform.localPosition = originalPosition;
        gameCamera.backgroundColor = originalColor;
    }

    private static AudioClip CreateTone(string clipName, float startFrequency, float endFrequency, float duration)
    {
        const int sampleRate = 44100;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        var samples = new float[sampleCount];
        float phase = 0f;

        for (int i = 0; i < sampleCount; i++)
        {
            float progress = (float)i / sampleCount;
            float frequency = Mathf.Lerp(startFrequency, endFrequency, progress);
            phase += 2f * Mathf.PI * frequency / sampleRate;
            float envelope = (1f - progress) * (1f - progress);
            samples[i] = Mathf.Sin(phase) * envelope * 0.35f;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static AudioClip CreateMusic()
    {
        const int sampleRate = 22050;
        const float noteDuration = 0.5f;
        const int notesPerLoop = 16;
        int sampleCount = Mathf.CeilToInt(sampleRate * noteDuration * notesPerLoop);
        float[] notes = { 220f, 277f, 330f, 277f, 196f, 247f, 294f, 247f };
        var samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float time = (float)i / sampleRate;
            int noteIndex = (int)(time / noteDuration) % notes.Length;
            float noteTime = time % noteDuration;
            float fade = Mathf.Min(1f, noteTime * 18f, (noteDuration - noteTime) * 18f);
            float frequency = notes[noteIndex];
            float tone = Mathf.Sin(2f * Mathf.PI * frequency * time)
                + 0.35f * Mathf.Sin(2f * Mathf.PI * frequency * 2f * time);
            samples[i] = tone * fade * 0.08f;
        }

        AudioClip clip = AudioClip.Create("Runtime Loop Music", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
