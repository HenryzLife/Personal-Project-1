using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerControl : MonoBehaviour
{
    public float speed;
   
    public InputAction MoveAction;
    public Vector2 moveInput;

    void Start()
    {
        MoveAction.Enable();
    }

    
    void Update()
    {
        moveInput = MoveAction.ReadValue<Vector2>();    
        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y);
    }
}
