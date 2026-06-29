using UnityEngine;
using UnityEngine.UI;

public class PlayerRayCast : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameInput gameInput;
    public Text chestArea;
    void Start()
    {
        gameInput = GetComponent<GameInput>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 2f))
        {
            if(hit.collider.CompareTag("chest"))
            {
                chestArea.text = "Chest in range";
            }
            if (gameInput.isInteractPressed())
            {
                // Do something when the ray hits an object
                Chest chest = hit.collider.GetComponent<Chest>();
                if (chest != null)
                {
                    chest.OpenChest();
                }
            }
        }
        else
        {
            chestArea.text = "";
        }

    }
}
