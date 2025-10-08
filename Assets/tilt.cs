using UnityEngine;
using System.Collections;

public class Tilt : MonoBehaviour
{
    void Tilt.Start()
    {

    }

    public float speed = 10.0f;
    public int maxtilt = 10;

    void Update()
    {
        float translation = Input.GetAxis("Horizontal") * speed;
        float rotation = Input.GetAxis("Vertical") * speed;

        translation *= Time.deltaTime;
        rotation *= Time.deltaTime;

        transform.Rotate(0, 0, -translation);

        transform.Rotate(rotation, 0, 0);
    }
}