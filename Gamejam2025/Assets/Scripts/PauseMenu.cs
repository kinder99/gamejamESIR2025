using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public static bool pause = false; 
    public GameObject pauseMenuUI;
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.P)){
            Pause_manager();
        }
    }

    public void Pause_manager(){
        if(pause){
                Unpause();
            }
            else {
                Paused();
            }

    }
    void Paused(){
        pause = !pause;
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0;

    }
    void Unpause(){
        pause = !pause;
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1;
    }
}
