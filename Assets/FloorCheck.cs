using UnityEngine;
using TMPro;

public class TMPDropdownHandler : MonoBehaviour
{
    public TMP_Dropdown tmpDropdown;
    public GameObject g1, g2, g3, g4;

    void Start()
    {
        tmpDropdown.onValueChanged.AddListener(OnDropdownValueChanged);
        OnDropdownValueChanged(tmpDropdown.value); // Start par initialize
    }

    void OnDropdownValueChanged(int index)
    {
        if (index == 0)
        {
            g1.SetActive(true);
            g2.SetActive(true);
            g3.SetActive(false);
            g4.SetActive(false);
        }
        else if (index == 1)
        {
            g1.SetActive(false);
            g2.SetActive(false);
            g3.SetActive(true);
            g4.SetActive(true);
        }
    }
}
