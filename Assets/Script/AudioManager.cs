using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager singleton;
    public AudioClip[] clips; // ✅ Perbaikan di sini
    private AudioSource audioSource;

    private void Awake()
    {
        singleton = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void playSound(int clipIndex)
    {
        if (clipIndex >= 0 && clipIndex < clips.Length)
        {
            audioSource.PlayOneShot(clips[clipIndex]);
        }
        else
        {
            Debug.LogWarning("clipIndex out of range!");
        }
    }
}
