using TMPro;
using UnityEngine;

public class Souvenir : MonoBehaviour
{
    public Transform joueur;
    public Transform bille;
    public Transform[] eclats;
    public TMP_Text zoneTexte;
    [TextArea] public string souvenir;
    public AudioClip son;
    public float distance = 1.1f;   // distance pour toucher la fleur
    public float duree = 8f;        // durée du souvenir

    static Souvenir actuel;
    float temps = -1f;              // -1 = rien ne se passe
    bool pret = true;
    Vector3 tailleBille;
    Vector3 tailleEclat;

    void Awake()
    {
        tailleBille = bille.localScale;
        tailleEclat = eclats[0].localScale;
        Cacher();
    }

    void Update()
    {
        if (temps < 0f)
        {
            Vector3 ecart = joueur.position - transform.position;
            ecart.y = 0f;
            if (ecart.magnitude > distance) pret = true;
            else if (pret) Commencer();
            return;
        }

        temps += Time.deltaTime;
        if (temps >= duree)
        {
            Cacher();
            return;
        }

        // Les éclats montent en tournant, puis disparaissent
        float ouverture = Mathf.SmoothStep(0f, 1f, temps / 1.5f);
        float fin = Mathf.Clamp01(duree - temps);
        for (int i = 0; i < eclats.Length; i++)
        {
            float angle = i * 2f * Mathf.PI / eclats.Length + temps * 1.5f;
            float rayon = 0.7f * ouverture;
            float hauteur = 0.6f + ouverture * (0.3f + 0.12f * i);
            eclats[i].position = transform.position
                + new Vector3(Mathf.Cos(angle) * rayon, hauteur, Mathf.Sin(angle) * rayon);
            eclats[i].localScale = tailleEclat * (ouverture * fin);
        }

        if (zoneTexte != null) zoneTexte.alpha = Mathf.Min(ouverture, fin);
    }

    void Commencer()
    {
        if (actuel != null && actuel != this) actuel.Cacher();
        actuel = this;
        pret = false;
        temps = 0f;
        bille.localScale = Vector3.zero;
        if (zoneTexte != null)
        {
            zoneTexte.text = souvenir;
            zoneTexte.alpha = 0f;
        }
        if (son != null) AudioSource.PlayClipAtPoint(son, transform.position, 0.6f);
    }

    void Cacher()
    {
        temps = -1f;
        if (bille != null) bille.localScale = tailleBille;
        foreach (Transform e in eclats)
            if (e != null) e.localScale = Vector3.zero;

        if (actuel == this)
        {
            actuel = null;
            if (zoneTexte != null) zoneTexte.text = "";
        }
    }

    // Si on change de monde pendant un souvenir, il s'efface
    void OnDisable()
    {
        if (temps >= 0f) Cacher();
    }
}