using UnityEngine;

public class Papillon : MonoBehaviour
{
    public Transform aileGauche;
    public Transform aileDroite;
    public bool volSurPlace;      // vrai pour le papillon qui attend

    Vector3 depart;
    Vector3 dernierePosition;
    float decalage;

    void Start()
    {
        depart = transform.localPosition;
        dernierePosition = transform.position;
        decalage = Random.value * 10f;
    }

    void LateUpdate()
    {
        float t = Time.time + decalage;

        // Battement des ailes
        float angle = 20f + 45f * Mathf.Sin(t * 12f);
        aileDroite.localRotation = Quaternion.Euler(0f, 0f, angle);
        aileGauche.localRotation = Quaternion.Euler(0f, 0f, -angle);

        // Petit vol en rond
        if (volSurPlace)
            transform.localPosition = depart + new Vector3(
                Mathf.Cos(t) * 0.25f, Mathf.Sin(t * 2f) * 0.08f, Mathf.Sin(t) * 0.25f);

        // Il regarde dans la direction où il vole
        Vector3 direction = transform.position - dernierePosition;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.000001f)
            transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(-25f, 0f, 0f);
        dernierePosition = transform.position;
    }
}