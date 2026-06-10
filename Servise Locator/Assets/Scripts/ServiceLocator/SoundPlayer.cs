using UnityEngine;

public class SoundPlayer : ISoundPlayer
{
    private readonly AudioSource audioSource;
    private readonly AudioClip openSound;
    private readonly AudioClip closeSound;

    public SoundPlayer(AudioSource audioSource, AudioClip openSound, AudioClip closeSound)
    {
        this.audioSource = audioSource;
        this.openSound = openSound;
        this.closeSound = closeSound;
    }

    public void PlayOpenSound()
    {
        if (audioSource != null && openSound != null)
            audioSource.PlayOneShot(openSound);
    }

    public void PlayCloseSound()
    {
        if (audioSource != null && closeSound != null)
            audioSource.PlayOneShot(closeSound);
    }
}