using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class FleursChambre
{
    const string Dossier = "Assets/_Reverie/Materials/";

    [MenuItem("Reverie/Fleurs et tableaux")]
    static void Creer()
    {
        Transform modele = Chercher("FleurModele");
        Transform reel = Chercher("MondeReel");
        if (modele == null || reel == null)
        {
            Debug.LogError("FleurModele ou MondeReel introuvable");
            return;
        }
        modele.gameObject.SetActive(true);

        Material bleu = Briller(modele, "FleurBleue", new Color(0.15f, 0.45f, 1f));
        Material jaune = Briller(modele, "FleurJaune", new Color(1f, 0.8f, 0.15f));
        Material rouge = Briller(modele, "FleurRouge", new Color(1f, 0.15f, 0.2f));
        if (bleu == null) return;

        // Monde du reve : une fleur a la place de chaque sphere
        Fleur(modele, "FleurBleue", bleu);
        Fleur(modele, "FleurJaune", jaune);
        Fleur(modele, "FleurRouge", rouge);

        // Monde reel : un tableau a la place de chaque cube
        Transform ancien = reel.Find("Tableaux");
        if (ancien != null) Object.DestroyImmediate(ancien.gameObject);
        Transform tableaux = new GameObject("Tableaux").transform;
        Tableau(modele, tableaux, "Code1", bleu);
        Tableau(modele, tableaux, "Code2", jaune);
        Tableau(modele, tableaux, "Code3", rouge);
        tableaux.SetParent(reel, true);

        modele.gameObject.SetActive(false);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Fleurs et tableaux créés !");
    }

    static void Fleur(Transform modele, string nom, Material brillant)
    {
        Transform sphere = Chercher(nom);
        if (sphere == null) { Debug.LogWarning("Introuvable : " + nom); return; }

        Transform ancien = sphere.Find("Modele");
        if (ancien != null) Object.DestroyImmediate(ancien.gameObject);

        // La sphere reste cliquable mais devient invisible
        sphere.GetComponent<MeshRenderer>().enabled = false;
        Transform f = Copier(modele, brillant, 1.3f);
        Bounds b = Limites(f);
        Vector3 p = sphere.position;
        f.position += new Vector3(p.x - b.center.x, -b.min.y, p.z - b.center.z);
        f.SetParent(sphere, true);
    }

    static void Tableau(Transform modele, Transform parent, string nom, Material brillant)
    {
        Transform cube = Chercher(nom);
        if (cube == null) { Debug.LogWarning("Introuvable : " + nom); return; }
        float z = cube.position.z;
        cube.gameObject.SetActive(false);

        Cube(parent, "Cadre", new Vector3(-4.86f, 1.5f, z), new Vector3(0.08f, 1.2f, 1f), "PorteBois");
        Cube(parent, "Toile", new Vector3(-4.81f, 1.5f, z), new Vector3(0.02f, 1f, 0.8f), "PlafondChambre");

        // Fleur aplatie contre la toile
        Transform plat = new GameObject("FleurPeinte").transform;
        Transform f = Copier(modele, brillant, 0.8f);
        f.position -= Limites(f).center;
        f.SetParent(plat, true);
        plat.localScale = new Vector3(0.25f, 1f, 1f);
        plat.position = new Vector3(-4.73f, 1.5f, z);
        plat.SetParent(parent, true);
    }

    static void Cube(Transform parent, string nom, Vector3 position, Vector3 taille, string materiau)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = nom;
        Object.DestroyImmediate(c.GetComponent<Collider>());
        c.transform.position = position;
        c.transform.localScale = taille;
        c.transform.SetParent(parent, true);
        Material m = AssetDatabase.LoadAssetAtPath<Material>(Dossier + materiau + ".mat");
        if (m != null) c.GetComponent<Renderer>().sharedMaterial = m;
    }

    static Transform Copier(Transform modele, Material brillant, float hauteur)
    {
        GameObject copie = Object.Instantiate(modele.gameObject);
        copie.name = "Modele";
        foreach (Collider c in copie.GetComponentsInChildren<Collider>())
            Object.DestroyImmediate(c);
        foreach (Light l in copie.GetComponentsInChildren<Light>())
            l.color = brillant.GetColor("_BaseColor");
        foreach (Renderer r in copie.GetComponentsInChildren<Renderer>())
        {
            Material[] mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
                if (mats[i] != null && mats[i].IsKeywordEnabled("_EMISSION")) mats[i] = brillant;
            r.sharedMaterials = mats;
        }
        float h = Limites(copie.transform).size.y;
        if (h > 0f) copie.transform.localScale *= hauteur / h;
        return copie.transform;
    }

    static Material Briller(Transform modele, string nom, Color couleur)
    {
        Material source = null;
        foreach (Renderer r in modele.GetComponentsInChildren<Renderer>())
            foreach (Material m in r.sharedMaterials)
                if (m != null && m.IsKeywordEnabled("_EMISSION")) source = m;
        if (source == null)
        {
            Debug.LogError("Aucune partie lumineuse trouvée dans FleurModele");
            return null;
        }

        string chemin = Dossier + "Brillant_" + nom + ".mat";
        Material resultat = AssetDatabase.LoadAssetAtPath<Material>(chemin);
        if (resultat == null)
        {
            resultat = new Material(source);
            AssetDatabase.CreateAsset(resultat, chemin);
        }
        resultat.SetColor("_BaseColor", couleur);
        resultat.SetColor("_EmissionColor", couleur * 1.5f);
        EditorUtility.SetDirty(resultat);
        return resultat;
    }

    static Transform Chercher(string nom)
    {
        foreach (GameObject racine in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (Transform t in racine.GetComponentsInChildren<Transform>(true))
                if (t.name == nom) return t;
        return null;
    }

    static Bounds Limites(Transform t)
    {
        Renderer[] r = t.GetComponentsInChildren<Renderer>();
        if (r.Length == 0) return new Bounds(t.position, Vector3.zero);
        Bounds b = r[0].bounds;
        foreach (Renderer x in r) b.Encapsulate(x.bounds);
        return b;
    }
}