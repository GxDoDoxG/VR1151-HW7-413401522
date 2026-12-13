using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float limitX = 7f;
    public GameManager director;

    public AudioClip coinClip;

    Animator animator;
    AudioSource audioSource;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        float h = 0f;
        if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) h -= 1f;
        if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) h += 1f;

        Vector3 p = transform.position;
        float newX = Mathf.Clamp(p.x + h * moveSpeed * Time.deltaTime, -limitX, limitX);
        bool isMoving = !Mathf.Approximately(newX, p.x);
        p.x = newX;
        transform.position = p;

        if (animator != null) animator.SetBool("isMoving", isMoving);
    }

    public void Catch(int value)
    {
        director.AddMoney(value);
        PlaySound(coinClip);
    }
    void PlaySound(AudioClip clip)
    {
        if (clip != null) audioSource.PlayOneShot(clip);
    }
}