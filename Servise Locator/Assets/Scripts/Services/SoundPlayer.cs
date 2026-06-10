using UnityEngine;

public class SoundPlayer : ISoundPlayer
{
    private readonly AudioSource audioSource;
    private readonly AudioClip openSound;
    private readonly AudioClip closeSound;
    private readonly AudioClip shootSound;
    private readonly AudioClip hitSound;

    public SoundPlayer(AudioSource audioSource, AudioClip openSound, AudioClip closeSound,
                       AudioClip shootSound, AudioClip hitSound)
    {
        this.audioSource = audioSource;
        this.openSound = openSound;
        this.closeSound = closeSound;
        this.shootSound = shootSound;
        this.hitSound = hitSound;
    }

    public void PlayOpenSound() => PlaySound(openSound);
    public void PlayCloseSound() => PlaySound(closeSound);
    public void PlayShootSound() => PlaySound(shootSound);
    public void PlayHitSound() => PlaySound(hitSound);

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}