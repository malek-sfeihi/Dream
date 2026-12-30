using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MenuPrincipal : MonoBehaviour
{
    public GameObject panneauMenu;
    public GameObject panneauPreferences;
    public GameObject panneauHistoire;
    public Slider sliderVolume;
    public Slider sliderSensibilite;
    public TMP_Text texteDifficulte;
    public TMP_Text texteCouleur;

    string[] difficultes = { "Facile", "Normal", "Difficile" };
    string[] couleurs = { "Violet", "Bleu", "Rose" };
    int difficulte;
    int couleur;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Relire les choix sauvegardés (ou la valeur par défaut)
        difficulte = PlayerPrefs.GetInt("Difficulte", 1);
        couleur = PlayerPrefs.GetInt("CouleurReve", 0);

        sliderVolume.minValue = 0f;
        sliderVolume.maxValue = 1f;
        sliderVolume.value = PlayerPrefs.GetFloat("Volume", 0.8f);
        AudioListener.volume = sliderVolume.value;

        sliderSensibilite.minValue = 0.2f;
        sliderSensibilite.maxValue = 3f;
        sliderSensibilite.value = PlayerPrefs.GetFloat("Sensibilite", 1f);

        sliderVolume.onValueChanged.AddListener(ChangerVolume);
        sliderSensibilite.onValueChanged.AddListener(ChangerSensibilite);

        AfficherTextes();
        if (panneauHistoire != null) panneauHistoire.SetActive(false);
        FermerPreferences();
    }

    // Bouton Jouer : ouvre la page d'histoire
    public void Jouer()
    {
        if (panneauHistoire == null)
        {
            Commencer();
            return;
        }
        panneauMenu.SetActive(false);
        panneauHistoire.SetActive(true);
    }

    // Bouton Commencer : lance le jeu
    public void Commencer()
    {
        SceneManager.LoadScene("Chambre");
    }

    public void OuvrirPreferences()
    {
        panneauMenu.SetActive(false);
        panneauPreferences.SetActive(true);
    }

    public void FermerPreferences()
    {
        PlayerPrefs.Save();
        panneauPreferences.SetActive(false);
        panneauMenu.SetActive(true);
    }

    public void ChangerDifficulte()
    {
        difficulte = (difficulte + 1) % difficultes.Length;
        PlayerPrefs.SetInt("Difficulte", difficulte);
        AfficherTextes();
    }

    public void ChangerCouleur()
    {
        couleur = (couleur + 1) % couleurs.Length;
        PlayerPrefs.SetInt("CouleurReve", couleur);
        AfficherTextes();
    }

    public void Quitter()
    {
        Application.Quit();
    }

    void ChangerVolume(float valeur)
    {
        AudioListener.volume = valeur;
        PlayerPrefs.SetFloat("Volume", valeur);
    }

    void ChangerSensibilite(float valeur)
    {
        PlayerPrefs.SetFloat("Sensibilite", valeur);
    }

    void AfficherTextes()
    {
        texteDifficulte.text = "Difficulté : " + difficultes[difficulte];
        texteCouleur.text = "Couleur du rêve : " + couleurs[couleur];
    }
}