using UnityEngine;

public class HookLauncher : MonoBehaviour
{
    public GameObject hookPrefab;
    public Transform cameraTransform;

    void Update()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            LaunchHook();
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
        LaunchHook();
        }
    }

    void LaunchHook()
    {
        Vector3 spawnPos = cameraTransform.position + cameraTransform.forward * 0.5f;
        Quaternion spawnRot = cameraTransform.rotation;
        Instantiate(hookPrefab, spawnPos, spawnRot);
    }
}
