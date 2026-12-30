using UnityEngine;
using UnityEngine.UI;

public class ViseurMagique : MonoBehaviour
{
    public Image image;
    public float distance = 8f;   // comme dans EnigmeCouleurs
    public Color couleurNormale = new Color(0.96f, 0.93f, 1f, 0.8f);
    public Color couleurCible = new Color(1f, 0.86f, 0.45f, 1f);

    Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void LateUpdate()
    {
        if (cam == null) return;

        // Est-ce que je vise une fleur ou une étoile ?
        bool cible = false;
        Ray rayon = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(rayon, out RaycastHit touche, distance))
        {
            string nom = touche.collider.name;
            cible = nom.StartsWith("Fleur") || nom.StartsWith("Etoile");
        }

        // Changement en douceur
        float vitesse = 12f * Time.deltaTime;
        image.color = Color.Lerp(image.color, cible ? couleurCible : couleurNormale, vitesse);
        transform.localScale = Vector3.Lerp(
            transform.localScale, Vector3.one * (cible ? 1.5f : 1f), vitesse);
    }
}