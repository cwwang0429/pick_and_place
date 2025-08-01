using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            float mouse_dx = Input.GetAxis("Mouse X") * 3;
            float mouse_dy = Input.GetAxis("Mouse Y") * 3;

            if (Mathf.Abs(mouse_dx) > 0 || Mathf.Abs(mouse_dy) > 0)
            {
                // get the camera eular angle 
                Vector3 currentCameraAngle = transform.rotation.eulerAngles;

                currentCameraAngle.x = Mathf.Repeat(currentCameraAngle.x + 180f, 360f) - 180f;       // always true 0 ~ 180
                currentCameraAngle.y += mouse_dx;                       // unity yaw Y, right is positive, left i negative
                currentCameraAngle.x -= mouse_dy;                       // unity pitch X, up is negative, down is positive

                Quaternion cameraRotation = Quaternion.identity;
                cameraRotation.eulerAngles = new Vector3(currentCameraAngle.x, currentCameraAngle.y, 0);
                transform.rotation = cameraRotation;
            }
        }
    }
}
