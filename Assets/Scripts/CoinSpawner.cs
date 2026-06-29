using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject goldCoin;
    public GameObject silverCoin;
    public GameObject bronzeCoin;

    public Key key;

    private float maxX = 2f;
    private float minX = -7f;
    private float maxZ = 14f;
    private float minZ = -7f;

    private Vector3 noSpawnCenter = new Vector3(0.210f, 1f, 7.01f);
    private float noSpawnRadius = 2f; // Adjust as needed

    void Start()
    {
        SpawnCoin();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SpawnCoin()
    {
        Vector3 randomPosition;
        Quaternion randomRotation;
        
        do
        {
            float randomX = Random.Range(minX, maxX);
            float randomZ = Random.Range(minZ, maxZ);
            randomPosition = new Vector3(randomX, 1f, randomZ);
            float randomY = Random.Range(0, 360);
            randomRotation = Quaternion.Euler(0, randomY, 0);
        }while(Vector3.Distance(randomPosition, noSpawnCenter) < noSpawnRadius);



        int randomCoin = Random.Range(0, 100);
        if (randomCoin < 10) // 10% chance for gold coin
        {
            Instantiate(goldCoin, randomPosition, randomRotation);
        }
        else if (randomCoin < 30) // 30% chance for silver coin
        {
            Instantiate(silverCoin, randomPosition, randomRotation);
        }
        else
        {
            Instantiate(bronzeCoin, randomPosition, randomRotation);
        }
    }

    public void SpawnKey()
    {
        float randomX = Random.Range(minX, maxX);
        float randomZ = Random.Range(minZ, maxZ);
        Vector3 randomPosition = new Vector3(randomX, 1f, randomZ);
        float randomY = Random.Range(0, 360);
        Quaternion randomRotation = Quaternion.Euler(0, randomY, 0);

        Instantiate(key.gameObject, randomPosition, randomRotation);
    }
}
