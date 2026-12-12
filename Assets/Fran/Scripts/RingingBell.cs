using UnityEngine;
using UnityEngine.Events;

public class RingingBell : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private UnityEvent onBellPressed;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Press()
    {
        Debug.Log("DING DING MOTHERF*****S");

        if (audioSource != null) audioSource.Play();

        onBellPressed?.Invoke();
    }
}
