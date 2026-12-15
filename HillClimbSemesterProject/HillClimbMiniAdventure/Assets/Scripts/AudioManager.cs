using UnityEngine;

/// Plays the music and all sound effects. One copy stays alive while scenes change.
public class AudioManager : MonoBehaviour
{
    public enum Sound { Coin, Fuel, Bump, Crash, Win, Lose, Click }

    private static AudioManager instance;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource effectSource;
    [Tooltip("One clip per sound, in the order Coin, Fuel, Bump, Crash, Win, Lose, Click.")]
    [SerializeField] private AudioClip[] clips;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);   // another scene already created the AudioManager
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        musicSource.Play();
    }

    public static void Play(Sound sound)
    {
        if (instance != null) instance.effectSource.PlayOneShot(instance.clips[(int)sound]);
    }
}
