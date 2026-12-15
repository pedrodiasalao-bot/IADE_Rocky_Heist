using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource musicSource; // Drag the looping AudioSource here
    public AudioSource sfxSource;   // Drag the second AudioSource here

    [Header("Music")]
    public AudioClip menuMusic;
    public AudioClip sneakyMusic;

    [Header("SFX")]
    public AudioClip stepClip;
    public AudioClip jumpClip;
    public AudioClip landClip;
    public AudioClip qteHitClip;
    public AudioClip dialoguePopClip;
    public AudioClip sweatClip;

    void Awake()
    {
        instance = this;
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource.clip == clip) return;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void PlayStep()
    {
        sfxSource.pitch = Random.Range(0.85f, 1.15f);
        sfxSource.PlayOneShot(stepClip);
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.pitch = 1f;
        sfxSource.PlayOneShot(clip);
    }
}
