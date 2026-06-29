using UnityEngine;

public class Chest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    bool isOpen = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OpenChest()
    {
            Debug.Log("Chest opened!");
            isOpen = true;
    }

    public bool isChestOpen()
    {
        return isOpen;
    }
}
