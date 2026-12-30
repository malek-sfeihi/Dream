using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class WorldSwitcher : MonoBehaviour
{
    public GameObject mondeReel;
    public GameObject mondeReve;

    [Header("Ambiance")]
    public Material cielReel;
    public Material cielReve;
    public Color couleurReel = new Color(0.25f, 0.3f, 0.45f);
    public Color couleurReve = new Color(0.55f, 0.3f, 0.7f);

    private bool dansLeReve = false;
    private Transform joueur;

    void Start()
    {
        GameObject objetJoueur = GameObject.FindWithTag("Player");
        if (objetJoueur != null) joueur = objetJoueur.transform;

        // 0 = Violet (couleur de l'Inspector), 1 = Bleu, 2 = Rose
        int choix = PlayerPrefs.GetInt("CouleurReve", 0);
        if (choix == 1) TeinterReve(new Color(0.15f, 0.4f, 0.85f));
        if (choix == 2) TeinterReve(new Color(0.85f, 0.3f, 0.6f));

        AppliquerMonde();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (SolVaDisparaitre()) return;
            dansLeReve = !dansLeReve;
            AppliquerMonde();
        }
    }

    // Vrai si le joueur est debout sur un objet du monde qu'on va cacher
    bool SolVaDisparaitre()
    {
        if (joueur == null) return false;
        Transform mondeActuel = dansLeReve ? mondeReve.transform : mondeReel.transform;
        Vector3 origine = joueur.position + Vector3.up * 0.5f;

        foreach (RaycastHit hit in Physics.SphereCastAll(origine, 0.3f, Vector3.down, 0.6f))
            if (hit.collider.transform.IsChildOf(mondeActuel)) return true;

        return false;
    }

    void TeinterReve(Color teinte)
    {
        couleurReve = teinte;
        foreach (Light lumiere in mondeReve.GetComponentsInChildren<Light>(true))
            lumiere.color = Color.Lerp(lumiere.color, teinte, 0.7f);
    }

    void AppliquerMonde()
    {
        mondeReel.SetActive(!dansLeReve);
        mondeReve.SetActive(dansLeReve);

        Material ciel = dansLeReve ? cielReve : cielReel;
        Color couleur = dansLeReve ? couleurReve : couleurReel;

        if (ciel != null) RenderSettings.skybox = ciel;
        RenderSettings.fogColor = couleur;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = couleur;
    }
}