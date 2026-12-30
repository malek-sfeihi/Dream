using UnityEngine;

public class Flotter : MonoBehaviour
{
    public float hauteur = 0.2f;
    public float vitesse = 1f;
    public float rotation = 20f;
    Vector3 depart;

    void Awake()
    {
        depart = transform.position;
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * vitesse + depart.x) * hauteur;
        transform.position = depart + Vector3.up * y;
        transform.Rotate(0, rotation * Time.deltaTime, 0, Space.World);
    }
}