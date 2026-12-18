using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Méthode à appeler depuis le OnClick du bouton
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
