using UnityEngine;

public class paddle_2_movements : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // if the player presses the up arrow
        if (Input.GetKey(KeyCode.UpArrow))
        {
            transform.Translate(0f, 0.01f, 0f);
        }
        // if the player presses the down arrow
        if (Input.GetKey(KeyCode.DownArrow))
        {
            transform.Translate(0f, -0.01f, 0f);
        }
    }
}
