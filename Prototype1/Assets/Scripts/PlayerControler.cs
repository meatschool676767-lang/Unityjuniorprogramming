
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float speed = 5.0f;
    public float turnspeed;
    public InputAction moveaction;
    public Vector2 moveInput;
    public object moveAction;


    void Start()
    {
        moveaction.Enable();
    }

     void Update()
    {
        moveInput = moveaction.ReadValue<Vector2>();

        // Move the vehicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed);

        transform.Translate(Vector3.right * Time.deltaTime * turnspeed);
    }
}

