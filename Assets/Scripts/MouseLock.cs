using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public Transform playerBody;

    float xRotation = 0f;

    public float sensitivity = 150f;

    void Update()
    {
        float mouseX =
            Input.GetAxis("Mouse X")
            * sensitivity
            * Time.deltaTime;

        float mouseY =
            Input.GetAxis("Mouse Y")
            * sensitivity
            * Time.deltaTime;

        xRotation -= mouseY;

        xRotation = Mathf.Clamp( //カメラ制限
            xRotation,
            -80f,
            80f
        );

        transform.localRotation =
            Quaternion.Euler(
                xRotation,
                0f,
                0f
            );

        playerBody.Rotate(Vector3.up * mouseX);
    }
}

