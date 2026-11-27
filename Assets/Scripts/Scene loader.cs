using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Sceneloader : MonoBehaviour
{
    public void respawn()
    {
        int SceneNumber = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(SceneNumber);
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) { return; }
        player.GetComponent<StarterAssetsInputs>().cursorLocked = true;


    }
    public void Quit()
    {
        Application.Quit();
    }

}
