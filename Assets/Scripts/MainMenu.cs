using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour {
    [Header("Назва сцени з грою (точно як у папці Scenes)")]
    public string gameSceneName = "SampleScene";

    // Викликається при натисканні кнопки "ГРАТИ"
    public void PlayGame() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    // Викликається при натисканні кнопки "ВИХІД"
    public void QuitGame() {
        Application.Quit();
        Debug.Log("Вихід із гри спрацював");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}