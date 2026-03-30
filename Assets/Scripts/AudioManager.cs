using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Global reference
    public static AudioManager instance;

    [Header("Sound Effects")]
    public AudioClip shootSound;
    public AudioClip explosionSound;
    public AudioClip damageSound;

    [Header("Volume")]
    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    private AudioSource audioSource;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // Get or add an AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    // -----------------------------------------------
    // Play any sound effect with one line of code!
    // -----------------------------------------------
    public void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip, sfxVolume);
        }
    }

    // Shortcut methods for easy calling
    public void PlayShoot()   => PlaySound(shootSound);
    public void PlayExplosion() => PlaySound(explosionSound);
    public void PlayDamage()  => PlaySound(damageSound);
}