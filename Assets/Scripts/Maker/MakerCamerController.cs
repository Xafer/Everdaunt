using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MakerCamerController : MonoBehaviour
{

    private bool rotating;
    private bool moving;

    [SerializeField] private float cameraRotationSpeed = 500;
    [SerializeField] private float cameraMovingSpeed = 500;

    [SerializeField] private Camera eye;

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Mouse X");
        float vertical = Input.GetAxis("Mouse Y");

        Vector3 movement = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
            movement += transform.forward;
        if (Input.GetKey(KeyCode.S))
            movement -= transform.forward;
        if (Input.GetKey(KeyCode.D))
            movement += transform.right;
        if (Input.GetKey(KeyCode.A))
            movement -= transform.right;

        if(rotating && movement.magnitude > 0)
        {
            transform.position += movement * Time.deltaTime * (cameraMovingSpeed / 32);
        }

        if (horizontal == 0 && vertical == 0)
            return;

        if (rotating)
        {
            transform.eulerAngles += (Vector3.up * horizontal - Vector3.right * vertical) * Time.deltaTime * cameraRotationSpeed;

        }

        if(moving)
            transform.position -= (transform.right * horizontal + transform.up * vertical) * Time.deltaTime * cameraMovingSpeed;
    }

    public void MoveCamera(float z)
    {
        eye.transform.localPosition -= Vector3.forward * z;
        eye.transform.localPosition = new Vector3(eye.transform.localPosition.x, eye.transform.localPosition.y,Mathf.Min(-1,eye.transform.localPosition.z));
    }

    public void SetRotating(bool rot)
    {
        rotating = rot;
    }
    public void SetMoving(bool move)
    {
        moving = move;
    }
}
