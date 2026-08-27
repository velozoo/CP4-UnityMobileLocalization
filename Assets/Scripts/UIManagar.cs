using UnityEngine;

public class UIManagar : MonoBehaviour
{
    public GameObject playScreen;
    public GameObject htpScreen;
    public GameObject optionsScreen;
    public GameObject exitScreen;

    public void TogglePlayScreen()
    {
        playScreen.SetActive(!playScreen.activeSelf);
    }
    public void ToggleHTPScreen()
    {
        htpScreen.SetActive(!htpScreen.activeSelf);
    }
    public void ToggleOptionsScreen()
    {
        optionsScreen.SetActive(!optionsScreen.activeSelf);
    }
    public void ToggleExitScreen()
    {
        exitScreen.SetActive(!exitScreen.activeSelf);
    }

}
