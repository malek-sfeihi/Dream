using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Chrono : MonoBehaviour
{
    public TMP_Text texte;
    public float tempsRestant = 300f;      // temps en Normal
    public float tempsDifficile = 30f;     // temps en Difficile

    void Start()
    {
        // 0 = Facile, 1 = Normal, 2 = Difficile
        int difficulte = PlayerPrefs.GetInt("Difficulte", 1);
        if (difficulte == 0) tempsRestant *= 1.5f;
        if (difficulte == 2) tempsRestant = tempsDifficile;
    }

    void Update()
    {
        tempsRestant -= Time.deltaTime;

        if (tempsRestant <= 0f)
        {
            SceneManager.LoadScene("GameOver");
            return;
        }

        int minutes = Mathf.FloorToInt(tempsRestant / 60f);
        int secondes = Mathf.FloorToInt(tempsRestant % 60f);
        texte.text = $"{minutes:00}:{secondes:00}";

        if (tempsRestant < 10f) texte.color = Color.red;
    }
}
