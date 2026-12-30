using UnityEngine;

public class RetourDepart : MonoBehaviour
{
    public float hauteurMin = -10f;
    private Vector3 depart;
    private CharacterController controleur;

    void Start()
    {
        depart = transform.position;
        controleur = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Mémorise la dernière plateforme grise
        if (controleur.isGrounded &&
            Physics.Raycast(transform.position + Vector3.up, Vector3.down,
                out RaycastHit hit, 2f, ~0, QueryTriggerInteraction.Ignore) &&
            hit.transform.parent == null)
        {
            depart = hit.collider.bounds.center + Vector3.up * 0.5f;
        }

        // Si le joueur tombe, il y retourne
        if (transform.position.y < hauteurMin)
        {
            controleur.enabled = false;
            transform.position = depart;
            controleur.enabled = true;
        }
    }
}