using UnityEngine;
using UnityEngine.SceneManagement;

public class Interaction : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = new Ray(transform.position, transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 2f))
            {
                if (hit.collider.CompareTag("Delivery"))
                {
                    SceneManager.LoadScene("TrayScene");
                }

                if (hit.collider.CompareTag("Table"))
                {
                    Debug.Log("Отдали заказ столу");
                }
            }
        }
    }
}