using UnityEngine;
using UnityEngine.SceneManagement;

public class MorceauBoite : MonoBehaviour
{
    public string sceneSuivante = "Jardin";
    public AudioClip sonMorceau;

    void Update()
    {
        transform.Rotate(0f, 60f * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider autre)
    {
        if (!autre.CompareTag("Player")) return;

        if (sonMorceau != null)
        {
            GameObject lecteur = new GameObject("SonMorceau");
            DontDestroyOnLoad(lecteur);
            AudioSource source = lecteur.AddComponent<AudioSource>();
            source.clip = sonMorceau;
            source.Play();
            Destroy(lecteur, sonMorceau.length + 0.1f);
        }

        SceneManager.LoadScene(sceneSuivante);
    }
}