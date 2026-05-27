using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public GameObject[] items;
    public Transform spawnPoint;

    public float timer = 5f;

    void Start()
    {
        InvokeRepeating("SpawnItem", 1f, timer);
    }

    void SpawnItem()
    {
        if (GameObject.FindGameObjectsWithTag("Food").Length < 5)
        {
            int rand = Random.Range(0, items.Length);

            Instantiate(items[rand],
                spawnPoint.position,
                Quaternion.identity);
        }
    }
}