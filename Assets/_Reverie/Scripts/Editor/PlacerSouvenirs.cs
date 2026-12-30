using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PlacerSouvenirs
{
    const string CheminMateriau = "Assets/_Reverie/Materials/Souvenir_Or.mat";

    [MenuItem("Reverie/Souvenirs (Chambre ou Jardin)")]
    static void Creer()
    {
        GameObject joueur = GameObject.Find("PlayerCapsule");
        GameObject indice = GameObject.Find("TexteIndice");
        if (joueur == null || indice == null)
        {
            Debug.LogError("Ouvre la Chambre ou le Jardin : PlayerCapsule ou TexteIndice introuvable.");
            return;
        }

        Vector3[] places;
        string[] textes;
        if (joueur.scene.name == "Chambre")
        {
            places = new[] { new Vector3(-2.5f, 0f, 1f), new Vector3(1.2f, 0f, -2.6f) };
            textes = new[]
            {
                "Cette boîte à musique... Maman me l'a offerte\npour chasser mes cauchemars.",
                "La petite danseuse me ressemble.\nMaman l'a imaginée pour que je ne sois jamais seule."
            };
        }
        else if (joueur.scene.name == "Jardin")
        {
            places = new[] { new Vector3(-1.3f, 0f, 1.3f), new Vector3(-2f, 0f, 24f) };
            textes = new[]
            {
                "Un soir, la boîte est tombée.\nLa clé et le cylindre ont disparu dans mes rêves.",
                "Quand la mélodie sera entière, je pourrai me réveiller.\nMaman m'attend."
            };
        }
        else
        {
            Debug.LogError("Cet outil marche seulement dans la Chambre et le Jardin.");
            return;
        }

        Transform reve = null;
        foreach (GameObject racine in joueur.scene.GetRootGameObjects())
            foreach (Transform t in racine.GetComponentsInChildren<Transform>(true))
                if (t.name == "MondeReve") reve = t;
        GameObject modele = Trouver<GameObject>("flower_purple");
        if (reve == null || modele == null)
        {
            Debug.LogError("MondeReve ou fleur violette introuvable.");
            return;
        }

        Transform ancien = reve.Find("Souvenirs");
        if (ancien != null) Object.DestroyImmediate(ancien.gameObject);
        Transform ancienTexte = indice.transform.parent.Find("TexteSouvenir");
        if (ancienTexte != null) Object.DestroyImmediate(ancienTexte.gameObject);

        TMP_Text zone = CreerTexte(indice);
        Material or = CreerMateriau();
        AudioClip son = Trouver<AudioClip>("son_fleur");
        GameObject parent = new GameObject("Souvenirs");

        for (int i = 0; i < places.Length; i++)
        {
            GameObject objet = new GameObject("Souvenir" + (i + 1));
            objet.transform.position = places[i];
            objet.transform.SetParent(parent.transform, true);

            PoserFleur(modele, places[i], objet.transform);

            GameObject lampe = new GameObject("Lueur");
            lampe.transform.SetParent(objet.transform, false);
            lampe.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            Light l = lampe.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color32(0xFF, 0xD9, 0x7A, 255);
            l.intensity = 1.5f;
            l.range = 2.5f;
            l.shadows = LightShadows.None;

            Souvenir s = objet.AddComponent<Souvenir>();
            s.joueur = joueur.transform;
            s.zoneTexte = zone;
            s.souvenir = textes[i];
            s.son = son;
            s.bille = Boule("Bille", 0.14f, or, objet.transform);
            s.bille.localPosition = new Vector3(0f, 0.8f, 0f);
            s.eclats = new Transform[10];
            for (int k = 0; k < s.eclats.Length; k++)
                s.eclats[k] = Boule("Eclat" + (k + 1), 0.07f, or, objet.transform);
        }

        parent.transform.SetParent(reve, true);
        EditorSceneManager.MarkSceneDirty(joueur.scene);
        Debug.Log("Souvenirs placés !");
    }

    static TMP_Text CreerTexte(GameObject indice)
    {
        GameObject objet = Object.Instantiate(indice, indice.transform.parent);
        objet.name = "TexteSouvenir";
        RectTransform r = objet.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = new Vector2(0f, 230f);
        r.sizeDelta = new Vector2(1500f, 160f);

        TMP_Text texte = objet.GetComponent<TMP_Text>();
        TMP_FontAsset police = Trouver<TMP_FontAsset>("Quicksand");
        if (police != null) texte.font = police;
        texte.fontSize = 42f;
        texte.color = new Color32(0xFF, 0xE9, 0xA8, 255);
        texte.alignment = TextAlignmentOptions.Center;
        texte.raycastTarget = false;
        texte.text = "";
        return texte;
    }

    static Material CreerMateriau()
    {
        Material m = AssetDatabase.LoadAssetAtPath<Material>(CheminMateriau);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(m, CheminMateriau);
        }
        m.SetColor("_BaseColor", new Color(2.2f, 1.6f, 0.6f, 1f));
        EditorUtility.SetDirty(m);
        AssetDatabase.SaveAssets();
        return m;
    }

    static Transform Boule(string nom, float taille, Material m, Transform parent)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        b.name = nom;
        Object.DestroyImmediate(b.GetComponent<Collider>());
        Renderer r = b.GetComponent<Renderer>();
        r.sharedMaterial = m;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        b.transform.SetParent(parent, false);
        b.transform.localScale = Vector3.one * taille;
        return b.transform;
    }

    static void PoserFleur(GameObject modele, Vector3 place, Transform parent)
    {
        GameObject fleur = (GameObject)PrefabUtility.InstantiatePrefab(modele);
        Bounds b = Limites(fleur);
        if (b.size.y > 0.0001f) fleur.transform.localScale *= 0.6f / b.size.y;
        b = Limites(fleur);
        fleur.transform.position += new Vector3(
            place.x - b.center.x, place.y - b.min.y, place.z - b.center.z);
        foreach (Collider c in fleur.GetComponentsInChildren<Collider>(true)) c.enabled = false;
        fleur.transform.SetParent(parent, true);
    }

    static Bounds Limites(GameObject objet)
    {
        Renderer[] rendus = objet.GetComponentsInChildren<Renderer>();
        if (rendus.Length == 0) return new Bounds(objet.transform.position, Vector3.zero);
        Bounds b = rendus[0].bounds;
        foreach (Renderer r in rendus) b.Encapsulate(r.bounds);
        return b;
    }

    static T Trouver<T>(string nom) where T : Object
    {
        foreach (string id in AssetDatabase.FindAssets(nom, new[] { "Assets/_Reverie" }))
        {
            T objet = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(id));
            if (objet != null) return objet;
        }
        return null;
    }
}