using UnityEngine;
using UnityEngine.SceneManagement;

public class EcranFin : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Rejouer()
    {
        SceneManager.LoadScene("Chambre");
    }

    public void AllerAuMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void Quitter()
    {
        Debug.Log("Quitter");
        Application.Quit();
    }
}