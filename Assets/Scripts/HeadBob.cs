using UnityEngine;

public class HeadBob : MonoBehaviour
{
    public float bobSpeed = 8f;
    public float bobAmount = 0.05f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        bool isMoving = h != 0 || v != 0;

        if (isMoving)
        {
            float yOffset =
                Mathf.Sin(Time.time * bobSpeed)
                * bobAmount;

            transform.localPosition =
                startPos +
                new Vector3(0, yOffset, 0);
        }
        else
        {
            transform.localPosition =
                Vector3.Lerp(
                    transform.localPosition,
                    startPos,
                    Time.deltaTime * 8f
                );
        }
    }
}