using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Logic : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public CoinSpawner coinSpawner;
    public PlayerMovement playerMovement;

    public float finalPositionY = 0f;

    public Chest chest;
    public Text text;
    public GameObject restartScreen;

    int score = 0;
    bool keyAccuired = false;
    bool keySpawned = false;
    public AudioSource Won;
    private bool hasWon = false;
    void Start()
    {
        playerMovement = GameObject.FindGameObjectsWithTag("player")[0].GetComponent<PlayerMovement>();
        chest = GameObject.FindGameObjectsWithTag("chest")[0].GetComponent<Chest>();
        Won = GetComponent<AudioSource>();
        if(restartScreen.activeSelf == true)
        {
            restartScreen.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (score >= 10)
        {

            if (keySpawned == false)
            {
                coinSpawner.SpawnKey();
                keySpawned = true;
            }
            if (!hasWon && keyAccuired == true && chest.isChestOpen())
            {
                hasWon = true;
                Win();
                playerMovement.SetCanMove(false);
            }


        }
    }

    public void AddScore(int value)
    {
        score += value;
        text.text = "Score: " + score;
        if (score <= 10)
        {

            coinSpawner.SpawnCoin();
        }
        

        

    }

    public void Win()
    {
        Debug.Log("You Win!");
        text.text = "You Win!";
        Won.Play();
        restartScreen.SetActive(true);
    }

    public void SetKeyAccuired(bool value)
    {
        keyAccuired = value;
    }

    public bool isKeyAccuired()
    {
        return keyAccuired;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
