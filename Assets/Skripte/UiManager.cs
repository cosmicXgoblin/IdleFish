using UnityEngine;

public class UiManager : MonoBehaviour
{
    public GameObject devMenu;

    public void OnClickDevButton()
    {
        OpenDevMenu();
    }

    private void OpenDevMenu()
    {
        devMenu.SetActive(true);
    }


}
