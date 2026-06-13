using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public Camera playerCamera;

    public PlayerPickup playerPickup;

    public float interactDistance = 3f;

    void Start()
    {
        playerPickup = GetComponent<PlayerPickup>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) 
        {
            if(playerPickup.IsHolding()) // オブジェクトを持っていたら離す
            {
                Debug.Log("離す");
                playerPickup.Drop();
                return;
            }

            TryInteract(); //持つ
        }
    }
    void TryInteract() //オブジェクトを持つ
    {
        Ray ray = new Ray( //rayを飛ばす,開始位置と向き
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            IInteractable interactable =
                hit.collider.GetComponent<IInteractable>(); //rayの触れた物体がIInteractableを実装していたら参照

            if (interactable != null)
            {
                interactable.Interact();
            }
        }
    }
}