using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuFirstSelectionController : MonoBehaviour
{
    public Button firstButton;

    void Start()
    {
        SelectButton();
    }

    void SelectButton()
    {
        EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
    }
}