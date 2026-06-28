using UnityEngine;

public class HookPickup : MonoBehaviour
{
    [Header("Drag your AR Camera here in the Inspector")]
    public HookLauncher playerLauncherScript; 

    void OnTriggerEnter(Collider other)
{
    // Check if the object that bumped us has the tag "MainCamera"
    if (other.CompareTag("MainCamera"))
    {
        if (playerLauncherScript != null)
        {
            playerLauncherScript.enabled = true;
            Debug.Log("SUCCESS: Hook Equipped!");
            Destroy(gameObject); 
        }
        else
        {
            Debug.LogError("Forgot to assign Launcher in Inspector!");
        }
    }
}
}