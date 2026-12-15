
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private float speed = 5.0f;
    private void Start()
    {
        
    }

    private void Update()
    {
        // Move the vehicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
    }
}

