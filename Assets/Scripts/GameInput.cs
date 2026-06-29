using UnityEngine;

public class GameInput : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private PlayerInputActions playerInputActions;
    void Start()
    {
        playerInputActions = new PlayerInputActions();
        playerInputActions.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public Vector2 getMovementVector()
    {
        return playerInputActions.Player.Move.ReadValue<Vector2>();
    }
    
    public bool isInteractPressed()
    {
        return playerInputActions.Player.Interact.WasPressedThisFrame();;
    }

    public bool isSpeedBoostPressed()
    {
        return playerInputActions.Player.IncreaseSpeed.IsPressed();
    }
}
