using UnityEngine;

public class CameraMenu : MonoBehaviour
{
    public float hauteur = 0.15f;
    public float angle = 4f;
    public float vitesse = 0.3f;
    Vector3 depart;
    Vector3 rotationDepart;

    void Start()
    {
        depart = transform.position;
        rotationDepart = transform.eulerAngles;
    }

    void Update()
    {
        float t = Time.time * vitesse;
        transform.position = depart + Vector3.up * Mathf.Sin(t * 2f) * hauteur;
        transform.eulerAngles = rotationDepart + Vector3.up * Mathf.Sin(t) * angle;
    }
}