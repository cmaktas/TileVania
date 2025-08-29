using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Bu bileşeni bir butona eklersen, buton tıklanınca tanımlı sesi oynatır.
/// </summary>
[RequireComponent(typeof(Button))]
public class UIButtonSoundPlayer : MonoBehaviour
{
    [SerializeField] private AudioClip clickSound;
    private Button button;
    private static AudioSource audioSource;

    private void Awake()
    {
        button = GetComponent<Button>();

        if (audioSource == null)
        {
            // Tüm sahnelerde kullanılacak singleton AudioSource
            GameObject obj = new GameObject("UIAudioSource");
            DontDestroyOnLoad(obj);
            audioSource = obj.AddComponent<AudioSource>();
        }

        button.onClick.AddListener(PlayClickSound);
    }

    private void PlayClickSound()
    {
        if (clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}
