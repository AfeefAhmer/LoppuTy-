
using UnityEngine;

public class KeypadDoor : MonoBehaviour
{
    private Animator anim;

    [SerializeField] private MoveableObject moveableObject;

    private const string animBoolName = "isOpen_Obj_";

    private bool unlocked = false;

    void Start()
    {
        anim = GetComponent<Animator>();

        if (anim == null)
        {
            Debug.LogError("Ovelta puuttuu Animator!");
        }

        if (moveableObject == null)
        {
            moveableObject = GetComponent<MoveableObject>();
        }
    }

    public void UnlockAndOpen()
    {
        if (unlocked)
            return;

        if (anim == null || moveableObject == null)
            return;

        unlocked = true;

        string animationName =
            animBoolName + moveableObject.objectNumber;

        anim.enabled = true;
        anim.SetBool(animationName, true);

        Debug.Log("Ovi avattiin oikealla koodilla!");
    }
}
