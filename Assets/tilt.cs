using UnityEngine;

public class tilt : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   Vector3 rotationVector = new Vector3(0, 30, 0);
        Quaternion rotation = Quaternion.Euler(0, 30, 0);
        transform.SetLocalPositionAndRotation(transform.localPosition, rotation);

    }
    }

    // Update is called once per frame
    void Update()
    {

    }
