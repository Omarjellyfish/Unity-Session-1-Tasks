using UnityEngine;
using TMPro;
public class UIHandler : MonoBehaviour
{
   [SerializeField]TMPro.TMP_InputField inputField;

    void Update()
    {
        if (inputField != null)
        {

            inputField.onEndEdit.AddListener(OnInputValueChanged);
        }
    }
    public void OnInputValueChanged(string input)
    {
         Debug.Log("User input: " + input);
        // Process the input as needed
    }

    public void OnButtonClick()
    {
         Debug.Log("Button clicked!");
        // Handle button click event
    }
}
