using TMPro;
using UnityEngine;

public class NotepadComponent : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;

    public void SetText(string content)
    {
        if (text != null)
        {
            text.text = content;
        }
    }
}