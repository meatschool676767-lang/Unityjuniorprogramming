
using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private float speed = 5.0f;
    public float turnspeed;
    public InputAction moveaction;
    private void Start()
    {
        
    }

    private void Update()
    {
        // Move the vehicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
        transform.Translate(Vector3.right * Time.deltaTime * turnspeed);
    }
}

