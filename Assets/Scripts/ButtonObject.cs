using UnityEngine;

public class ButtonObject :
    MonoBehaviour,
    IInteractable
{
    public void Interact()
    {
        Debug.Log("ボタンを押した！");
    }
}
