using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [SerializeField] private float _speed = 10;

    void Update()
    {
        Vector3 velocity = Vector3.zero;

        if (Input.GetKey(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) velocity.x -= 1;
        if (Input.GetKey(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) velocity.x += 1;
        if (Input.GetKey(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) velocity.z -= 1;
        if (Input.GetKey(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) velocity.z += 1;

        Vector3 direction = transform.forward * velocity.z + transform.right * velocity.x * 1.5f;
        direction.y = 0;
        direction.Normalize();

        transform.Translate(direction * Time.unscaledDeltaTime * _speed, Space.World);
    }
}
