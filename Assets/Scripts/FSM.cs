using UnityEngine;

public class FSM : MonoBehaviour
{
    public GameObject startScreen;
    public GameObject MenuScreen;
    public GameObject CreaditsScreen;
    public GameObject WinScreen;
    public GameObject LooseScreen;
    public GameObject GamePlayScreen;
    void Awake()
    {
        GoToStartScreen();
    }

    public void GoToMenu()
    {
        ResetScreen();
        MenuScreen.SetActive(true);

    }
    public void GoToStartScreen()
    {
        ResetScreen();
        startScreen.SetActive(true);
    }
    public void GoToCreaditsScreen()
    {
        ResetScreen();
        CreaditsScreen.SetActive(true);
    }
    public void GoToWinScreen()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ResetScreen();
        WinScreen.SetActive(true);
        GameManager.Instance.ResetGame();
    }
    public void GoToLooseScreen()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ResetScreen();
        LooseScreen.SetActive(true);
        GameManager.Instance.ResetGame();
    }
    public void GoToGamePlayScreen()
    {
        ResetScreen();
        Cursor.lockState = CursorLockMode.Locked; // Pins to center
        Cursor.visible = false;
        GamePlayScreen.SetActive(true);
    }
    public void ResetScreen() {
        startScreen.SetActive(false);
        MenuScreen.SetActive(false);
        CreaditsScreen.SetActive(false);
        WinScreen.SetActive(false);
        LooseScreen.SetActive(false);
        GamePlayScreen.SetActive(false);
        


    }
    public void QuitGame() {
        Debug.Log("Quit");
        Application.Quit();
    }

}
