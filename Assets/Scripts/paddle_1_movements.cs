using UnityEngine;

public class paddle_1_movement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // if the player presses the w arrow
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(0f, 0.01f, 0f);
        }
        // if the player presses the s arrow
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(0f, -0.01f, 0f);
        }
    }   
}

