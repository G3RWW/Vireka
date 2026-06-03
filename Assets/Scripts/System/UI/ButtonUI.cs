using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonController : MonoBehaviour
{
    [Header("Main UI")]
    public GameObject mainMenuUI;
    public GameObject settingsUI;

    [Header("Settings UI")]
    public GameObject settingsMainUI;
    public GameObject creditsUI;

    [Header("Build Indexes")]
    public int tutorialSceneIndex = 1;

    // =====================
    // MAIN MENU
    // =====================

    public void Pradeti()
    {
        SceneManager.LoadScene(tutorialSceneIndex);
    }

    public void Nustatymai()
    {
        mainMenuUI.SetActive(false);
        settingsUI.SetActive(true);

        settingsMainUI.SetActive(true);
        creditsUI.SetActive(false);
    }

    // =====================
    // SETTINGS
    // =====================

    public void AtidarytiKreditus()
    {
        settingsMainUI.SetActive(false);
        creditsUI.SetActive(true);
    }

    public void GriztiINustatymus()
    {
        creditsUI.SetActive(false);
        settingsMainUI.SetActive(true);
    }

    public void GriztiIMeniu()
    {
        settingsUI.SetActive(false);
        mainMenuUI.SetActive(true);
    }

    public void Iseiti()
    {
        Application.Quit();
    }
}
