using UnityEngine;

public class FishingHook : MonoBehaviour
{
    [Header("Physics Settings")]
    public float forwardSpeed = 12f;   // Increased default forward punch
    public float upwardLob = 4f;       // Dedicated upward lift
    [Header("Audio Settings")]
    public AudioClip CatchSound;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Combine a strong forward push with a controlled upward lift
        rb.velocity = (transform.forward * forwardSpeed) + (Vector3.up * upwardLob);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fish"))
        {
            if (CatchSound != null)
            {
                AudioSource.PlayClipAtPoint(CatchSound, transform.position);
            }
            Destroy(other.gameObject);  
            Destroy(gameObject);        
        }
    }
}