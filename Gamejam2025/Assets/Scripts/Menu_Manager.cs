using UnityEngine;
using UnityEngine.SceneManagement;
public class Menu_Manager : MonoBehaviour
{
    static public void Change_scene(string _sceneName)
    {
        SceneManager.LoadScene(_sceneName);
    }
    static public void Quit()
    {
        Application.Quit();
    }
}
