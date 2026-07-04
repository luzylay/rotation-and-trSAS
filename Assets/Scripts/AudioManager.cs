using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Sound Effects (Asigna en el Inspector)")]
    public AudioClip jumpSound;
    public AudioClip pickupSound;
    public AudioClip explosionSound;
    public AudioClip winSound;
    public AudioClip gameOverSound;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            GenerateMissingAudio();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void GenerateMissingAudio()
    {
        if (jumpSound == null) jumpSound = GenerateRetroSound(1, 44100, 0.2f, 400, 800, 1); // Sweep up
        if (pickupSound == null) pickupSound = GenerateRetroSound(1, 44100, 0.1f, 1000, 1200, 1); // High beep
        if (explosionSound == null) explosionSound = GenerateRetroSound(2, 44100, 0.4f, 100, 50, 1f); // Noise drop
        if (winSound == null) winSound = GenerateRetroSound(1, 44100, 1.0f, 400, 1200, 2); // Fast oscillation (arpeggio fake)
        if (gameOverSound == null) gameOverSound = GenerateRetroSound(1, 44100, 1.0f, 300, 100, 1); // Sweep down

        if (musicSource != null && musicSource.clip == null)
        {
            musicSource.clip = GenerateRetroSound(1, 44100, 2.0f, 150, 200, 0.3f);
            musicSource.Play();
        }
    }

    private AudioClip GenerateRetroSound(int type, int sampleRate, float duration, float startFreq, float endFreq, float volume)
    {
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];
        float increment = (endFreq - startFreq) / sampleCount;
        float currentFreq = startFreq;
        
        for (int i = 0; i < sampleCount; i++)
        {
            float time = i / (float)sampleRate;
            
            if (type == 1) // Square/Sine wave
            {
                samples[i] = Mathf.Sign(Mathf.Sin(2 * Mathf.PI * currentFreq * time)) * volume * 0.2f;
            }
            else if (type == 2) // Noise
            {
                samples[i] = Random.Range(-1f, 1f) * volume * 0.3f;
            }

            currentFreq += increment;
        }

        AudioClip clip = AudioClip.Create("ProceduralSound", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    public void PlayJumpSound()
    {
        if (jumpSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(jumpSound);
        }
    }

    public void PlayPickupSound()
    {
        if (pickupSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(pickupSound);
        }
    }

    public void PlayExplosionSound()
    {
        if (explosionSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(explosionSound);
        }
    }

    public void PlayWinSound()
    {
        if (winSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(winSound);
        }
    }

    public void PlayGameOverSound()
    {
        if (gameOverSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(gameOverSound);
        }
    }
}
