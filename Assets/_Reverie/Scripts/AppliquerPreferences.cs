using UnityEngine;
using StarterAssets;

public class AppliquerPreferences : MonoBehaviour
{
    void Start()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("Volume", 0.8f);

        FirstPersonController joueur = GetComponent<FirstPersonController>();
        if (joueur != null)
            joueur.RotationSpeed *= PlayerPrefs.GetFloat("Sensibilite", 1f);
    }
}