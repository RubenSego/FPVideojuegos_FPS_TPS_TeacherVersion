using System.Collections;
using StarterAssets;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryScreen : MonoBehaviour
{
    [Tooltip("Input of the player: its cursorLocked value decides if the cursor is locked when the game window gets the focus")]
    [SerializeField] private StarterAssetsInputs playerInputs;
    [Tooltip("Seconds before the game is paused, so the last explosion/effect can finish")]
    [SerializeField] private float pauseDelay = 0.5f;

    private bool isShown;

    public void Show()
    {
        if (isShown)
        {
            return;
        }

        isShown = true;
        gameObject.SetActive(true);

        if (playerInputs != null)
        {
            playerInputs.cursorLocked = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(PauseAfterDelay());
    }

    private IEnumerator PauseAfterDelay()
    {
        yield return new WaitForSeconds(pauseDelay);
        Time.timeScale = 0f;
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}