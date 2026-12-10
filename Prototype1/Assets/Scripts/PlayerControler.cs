
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    float speed = 5.0f;
    void Start()
    {
        
    }

    void Update()
    {
        // Move the vehicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
    }
}

