using UnityEngine;

public class FishSpawner : MonoBehaviour
{



    //Defining Variables
    public GameObject Fish_1;
    public GameObject Fish_2;
    public GameObject Fish_3;
    public GameObject Fish_4;

    public Transform spawnOrigin; 
    public Vector3 volumeSize = new Vector3(10, 5, 10);

    public float Time_1 = 1f;
    public float Time_2 = 2f;
    public float Time_3 = 3f;
    public float Time_4 = 4f;







    //Function for gettinga random position

    Vector3 GetRandomPosition()
    {
        float rand_x = Random.Range(-volumeSize.x / 2f, volumeSize.x / 2f);
        float rand_y = Random.Range(-volumeSize.y / 2f, volumeSize.y / 2f);
        float rand_z = Random.Range(-volumeSize.z / 2f, volumeSize.z / 2f);
        return spawnOrigin.position + new Vector3(rand_x, rand_y, rand_z);
    }







    //Spawning functions

    void Spawn_Fish_1()
    {
        Instantiate(Fish_1, GetRandomPosition(), Quaternion.identity);
    }

    void Spawn_Fish_2()
    {
        Instantiate(Fish_2, GetRandomPosition(), Quaternion.identity);
    }

    void Spawn_Fish_3()
    {
        Instantiate(Fish_3, GetRandomPosition(), Quaternion.identity);
    }

    void Spawn_Fish_4()
    {
        Instantiate(Fish_4, GetRandomPosition(), Quaternion.identity);
    }








    // Calling the spawn funcitons
    void Start()
    {
        InvokeRepeating(nameof(Spawn_Fish_1), Time_1, Time_1);
        InvokeRepeating(nameof(Spawn_Fish_2), Time_2, Time_2);
        InvokeRepeating(nameof(Spawn_Fish_3), Time_3, Time_3);
        InvokeRepeating(nameof(Spawn_Fish_4), Time_4, Time_4);
    }
}
