using UnityEngine;
using UnityEngine.InputSystem;

public class EnigmeCouleurs : MonoBehaviour
{
    public GameObject[] fleurs;   // dans le bon ordre
    public Transform porte;
    public float distance = 8f;

    [Header("Sons")]
    public AudioClip sonFleur;
    public AudioClip sonErreur;
    public AudioClip sonPorte;

    private int etape = 0;
    private bool resolue = false;
    private Vector3 tailleNormale;
    private Vector3 positionOuverte;
    private float[] notes = { 1f, 1.25f, 1.5f, 2f };   // do, mi, sol, do

    void Start()
    {
        tailleNormale = fleurs[0].transform.localScale;
        positionOuverte = porte.position + Vector3.down * 3.1f;
    }

    void Update()
    {
        if (resolue)
        {
            porte.position = Vector3.MoveTowards(
                porte.position, positionOuverte, 2f * Time.deltaTime);
            return;
        }

        bool clic = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool toucheF = Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;

        if (clic || toucheF)
        {
            Transform cam = Camera.main.transform;
            if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, distance))
                Toucher(hit.collider.gameObject);
        }
    }

    void Toucher(GameObject objet)
    {
        int index = System.Array.IndexOf(fleurs, objet);
        if (index < etape) return;   // pas une fleur, ou déjà activée

        if (index == etape)
        {
            objet.transform.localScale = tailleNormale * 1.4f;
            Jouer(sonFleur, notes[Mathf.Min(etape, notes.Length - 1)]);
            etape++;
            if (etape == fleurs.Length)
            {
                resolue = true;
                Jouer(sonPorte, 1f);
            }
        }
        else
        {
            etape = 0;
            Jouer(sonErreur, 1f);
            foreach (GameObject f in fleurs)
                f.transform.localScale = tailleNormale;
        }
    }

    void Jouer(AudioClip clip, float hauteur)
    {
        if (clip == null) return;
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.pitch = hauteur;
        source.Play();
        Destroy(source, clip.length / hauteur + 0.1f);
    }
}