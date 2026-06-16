using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 15f;

    public float stamina = 100f;
    public float maxStamina = 100f;

    public float staminaDrain;
    public float staminaRecovery = 100f;

    bool canRun = true;

    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        Cursor.lockState = CursorLockMode.Locked; //カーソル固定
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal"); //プレイヤー入力取得
        float v = Input.GetAxis("Vertical");

        bool isMoving = h != 0 || v != 0;

        staminaDrain = 10;

        if (Input.GetKey(KeyCode.LeftShift) && stamina > 0 && isMoving && canRun) //ダッシュと歩き
        {
                MoveControl(h, v, runSpeed);
            stamina -= staminaDrain * Time.deltaTime;
            Debug.Log("スタミナ:" + stamina);
        }
        else
        {
            MoveControl(h, v, walkSpeed);
            if (stamina < maxStamina)
            {
                stamina += staminaRecovery * Time.deltaTime;
            }
            else if (stamina > 100)
            {
                stamina = 100;
            }
        }
        if(stamina <= 0)
        {
            stamina = 0;
            canRun = false;
        }
        if(!canRun && stamina >= 40)
        {
            canRun = true;
        }


        Debug.Log("スタミナ:" + stamina);

    }

    void MoveControl(float h, float v, float speed)
    {
        Vector3 move = (transform.forward * v + transform.right * h).normalized; //正規化で斜め移動改善

        rb.linearVelocity = new Vector3(move.x * speed, rb.linearVelocity.y, move.z * speed);
    }
}
