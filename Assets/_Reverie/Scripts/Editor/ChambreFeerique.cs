using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ChambreFeerique
{
    const string Dossier = "Assets/_Reverie/Models/Nature";

    [MenuItem("Reverie/Chambre feerique (Chambre)")]
    static void Creer()
    {
        GameObject lit = GameObject.Find("bedSingle");
        Transform reve = null;
        if (lit != null)
            foreach (GameObject racine in lit.scene.GetRootGameObjects())
                foreach (Transform t in racine.GetComponentsInChildren<Transform>(true))
                    if (t.name == "MondeReve") reve = t;
        if (reve == null)
        {
            Debug.LogError("Ouvre la scène Chambre : bedSingle ou MondeReve introuvable.");
            return;
        }

        List<GameObject> champignons = Chercher("mushroom");
        List<GameObject> fleurs = Chercher("flower_purple");
        if (champignons.Count == 0)
        {
            Debug.LogError("Aucun champignon trouvé dans " + Dossier);
            return;
        }
        if (fleurs.Count == 0) fleurs = champignons;

        Transform ancien = reve.Find("DecorFeerique");
        if (ancien != null) Object.DestroyImmediate(ancien.gameObject);
        GameObject parent = new GameObject("DecorFeerique");
        parent.transform.SetParent(reve, false);

        // x, z, hauteur en mètres
        Vector3[] placesChampignons =
        {
            new Vector3(-4.2f, 4.2f, 1.9f), new Vector3(-3.2f, 4.5f, 0.9f),
            new Vector3(-4.5f, 3.1f, 0.6f), new Vector3(-4.5f, 0.6f, 0.8f),
            new Vector3(2.3f, 4.5f, 0.8f),  new Vector3(0.6f, -4.4f, 1.3f),
            new Vector3(-0.3f, -4.6f, 0.6f), new Vector3(-2.2f, -1.9f, 0.4f)
        };
        Vector3[] placesFleurs =
        {
            new Vector3(-2.5f, 4.6f, 0.5f), new Vector3(-4.6f, 2.3f, 0.5f),
            new Vector3(-4.6f, -0.4f, 0.5f), new Vector3(1.7f, 4.6f, 0.4f),
            new Vector3(1.4f, -4.6f, 0.5f), new Vector3(-1.8f, -2.4f, 0.35f),
            new Vector3(-3.6f, 3.6f, 0.4f)
        };

        int total = 0;
        for (int i = 0; i < placesChampignons.Length; i++)
            if (Poser(champignons[i % champignons.Count], placesChampignons[i], i, lit.transform.parent, parent.transform)) total++;
        for (int i = 0; i < placesFleurs.Length; i++)
            if (Poser(fleurs[i % fleurs.Count], placesFleurs[i], i, lit.transform.parent, parent.transform)) total++;

        Lumiere("LueurCoin", new Vector3(-3.6f, 1.2f, 3.6f), new Color32(0x4F, 0xD8, 0xFF, 255), parent.transform);
        Lumiere("LueurFond", new Vector3(0.6f, 0.9f, -3.7f), new Color32(0xFF, 0x6F, 0xD0, 255), parent.transform);

        EditorSceneManager.MarkSceneDirty(lit.scene);
        Debug.Log("Chambre féérique : " + total + " plantes placées !");
    }

    static List<GameObject> Chercher(string mot)
    {
        List<GameObject> liste = new List<GameObject>();
        foreach (string id in AssetDatabase.FindAssets(mot, new[] { Dossier }))
        {
            GameObject modele = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(id));
            if (modele != null) liste.Add(modele);
        }
        return liste;
    }

    static bool Poser(GameObject modele, Vector3 place, int numero, Transform decor, Transform parent)
    {
        GameObject objet = (GameObject)PrefabUtility.InstantiatePrefab(modele);
        objet.transform.rotation = Quaternion.Euler(0f, numero * 75f, 0f) * objet.transform.rotation;

        Bounds b = Limites(objet);
        if (b.size.y > 0.0001f) objet.transform.localScale *= place.z / b.size.y;
        b = Limites(objet);
        objet.transform.position += new Vector3(
            place.x - b.center.x, -b.min.y, place.y - b.center.z);
        b = Limites(objet);

        // Ne rien poser dans un meuble (les tapis ne comptent pas)
        if (decor != null)
        {
            foreach (Renderer r in decor.GetComponentsInChildren<Renderer>())
            {
                if (r.bounds.size.y > 0.15f && r.bounds.Intersects(b))
                {
                    Object.DestroyImmediate(objet);
                    return false;
                }
            }
        }

        // Le joueur peut passer à travers
        foreach (Collider c in objet.GetComponentsInChildren<Collider>(true)) c.enabled = false;
        objet.transform.SetParent(parent, true);
        return true;
    }

    static Bounds Limites(GameObject objet)
    {
        Renderer[] rendus = objet.GetComponentsInChildren<Renderer>();
        if (rendus.Length == 0) return new Bounds(objet.transform.position, Vector3.zero);
        Bounds b = rendus[0].bounds;
        foreach (Renderer r in rendus) b.Encapsulate(r.bounds);
        return b;
    }

    static void Lumiere(string nom, Vector3 position, Color couleur, Transform parent)
    {
        GameObject objet = new GameObject(nom);
        Light l = objet.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = couleur;
        l.intensity = 2f;
        l.range = 4f;
        l.shadows = LightShadows.None;
        objet.transform.position = position;
        objet.transform.SetParent(parent, true);
    }
}