
using UnityEngine;
using TMPro;
using System.Collections;

public class Keypad : MonoBehaviour
{
    [SerializeField] private TMP_Text Ans;
    [SerializeField] private KeypadDoor door;
    [SerializeField] private KeypadVisibility visibility;

    private string Answer = "6379";
    private bool unlocked = false;

    public void Number(int number)
    {
        if (unlocked || Ans == null)
            return;

        Ans.text += number.ToString();
    }

    public void Enter()
    {
        if (unlocked)
            return;

        if (Ans == null)
        {
            Debug.LogError("Keypad: Ans Text puuttuu!");
            return;
        }

        if (Ans.text == Answer)
        {
            if (door == null)
            {
                Debug.LogError("Keypad: KeypadDoor puuttuu Inspectorista!");
                return;
            }

            if (visibility == null)
            {
                Debug.LogError("Keypad: KeypadVisibility puuttuu Inspectorista!");
                return;
            }

            door.UnlockAndOpen();

            unlocked = true;
            visibility.Unlock();
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine(IncorrectMessage());
        }
    }

    IEnumerator IncorrectMessage()
    {
        Ans.text = "INCORRECT";

        yield return new WaitForSeconds(1f);

        Ans.text = "";
    }

    public void ResetCode()
    {
        StopAllCoroutines();

        if (Ans != null)
            Ans.text = "";
    }
}
