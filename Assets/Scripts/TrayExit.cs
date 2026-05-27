using UnityEngine;
using UnityEngine.SceneManagement;

public class TrayExit : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            SceneManager.LoadScene("HallScene");
        }
    }
}