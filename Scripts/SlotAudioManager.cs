using UnityEngine;

public class SlotAudioManager : MonoBehaviour
{
    [Header("_____Audio Source_____")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("_____Audio Clip_____")]
    public AudioClip background;
    public AudioClip leverPull;
    public AudioClip jackpot;

    private void Start()
    {
        if (musicSource != null && background != null)
        {
            musicSource.clip = background;
            musicSource.loop = true; // Ensures background music runs continuously
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
