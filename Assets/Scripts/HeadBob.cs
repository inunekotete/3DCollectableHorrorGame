using UnityEngine;

public class HeadBob : MonoBehaviour
{

    public PlayerController playerController;

    public float bobSpeed = 8f;
    public float bobAmount = 0.05f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
        playerController = GetComponentInParent<PlayerController>(); //自動読み取り

    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        float currentBobSpeed = bobSpeed; //揺れの早さ
        float currentBobAmount = bobAmount; //揺れ幅
        if(playerController.IsRunning) //playerが走っていればそれに応じた揺れにする
        {
            currentBobSpeed = bobSpeed * 1.8f;
            currentBobAmount = bobAmount * 1.5f;
        }

        bool isMoving = h != 0 || v != 0;

        if (isMoving)
        {
            float yOffset =
                Mathf.Sin(Time.time * currentBobSpeed)
                * currentBobAmount;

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