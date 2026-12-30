using UnityEngine;

public class ReveilMalek : MonoBehaviour
{
    public Transform tete;               // PlayerCameraRoot
    public float hauteurDepart = 0.35f;  // tête sur le lit
    public float duree = 2.5f;           // durée du réveil

    float hauteurFinale;
    float temps;

    void Start()
    {
        hauteurFinale = tete.localPosition.y;
        ChangerHauteur(hauteurDepart);
    }

    void Update()
    {
        temps += Mathf.Min(Time.deltaTime, 0.05f);
        float avance = Mathf.SmoothStep(0f, 1f, temps / duree);
        ChangerHauteur(Mathf.Lerp(hauteurDepart, hauteurFinale, avance));

        if (temps >= duree) enabled = false;
    }

    void ChangerHauteur(float y)
    {
        Vector3 p = tete.localPosition;
        p.y = y;
        tete.localPosition = p;
    }
}