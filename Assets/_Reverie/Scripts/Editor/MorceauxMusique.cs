using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class MorceauxMusique
{
    static Transform groupe;
    static Material or;

    [MenuItem("Reverie/Morceau de la boite")]
    static void Creer()
    {
        GameObject cle = GameObject.Find("MorceauBoite");
        GameObject cylindre = GameObject.Find("MorceauFinal");
        GameObject cible = cle != null ? cle : cylindre;
        if (cible == null) { Debug.LogError("Ouvre Chambre ou Jardin"); return; }

        CreerOr();
        Transform ancien = cible.transform.Find("Modele");
        if (ancien != null) Object.DestroyImmediate(ancien.gameObject);
        cible.GetComponent<MeshRenderer>().enabled = false;
        groupe = new GameObject("Modele").transform;

        if (cle != null) Cle(); else Cylindre();

        Light l = new GameObject("Lueur").AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(1f, 0.8f, 0.4f);
        l.intensity = 1.5f;
        l.range = 3f;
        l.transform.SetParent(groupe);

        groupe.position = cible.transform.position;
        groupe.SetParent(cible.transform, true);
        EditorSceneManager.MarkSceneDirty(cible.scene);
        Debug.Log("Morceau créé !");
    }

    static void Cle()
    {
        Piece(PrimitiveType.Cylinder, 0, -0.1f, 0, 0.07f, 0.3f, 0.07f);
        Piece(PrimitiveType.Sphere, -0.13f, 0.28f, 0, 0.24f, 0.24f, 0.07f);
        Piece(PrimitiveType.Sphere, 0.13f, 0.28f, 0, 0.24f, 0.24f, 0.07f);
        Piece(PrimitiveType.Sphere, 0, 0.44f, 0, 0.24f, 0.24f, 0.07f);
        Piece(PrimitiveType.Cube, 0.09f, -0.34f, 0, 0.16f, 0.06f, 0.05f);
        Piece(PrimitiveType.Cube, 0.07f, -0.23f, 0, 0.12f, 0.05f, 0.05f);
    }

    static void Cylindre()
    {
        Quaternion couche = Quaternion.Euler(0, 0, 90);
        Piece(PrimitiveType.Cylinder, 0, 0, 0, 0.3f, 0.3f, 0.3f).rotation = couche;
        Piece(PrimitiveType.Cylinder, -0.31f, 0, 0, 0.42f, 0.03f, 0.42f).rotation = couche;
        Piece(PrimitiveType.Cylinder, 0.31f, 0, 0, 0.42f, 0.03f, 0.42f).rotation = couche;

        // Les petits picots qui jouent la melodie
        for (int i = 0; i < 24; i++)
        {
            float x = -0.22f + (i % 6) * 0.088f;
            float a = i * 137.5f * Mathf.Deg2Rad;
            Piece(PrimitiveType.Sphere, x, Mathf.Sin(a) * 0.16f, Mathf.Cos(a) * 0.16f, 0.045f, 0.045f, 0.045f);
        }
    }

    static Transform Piece(PrimitiveType type, float x, float y, float z, float sx, float sy, float sz)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.GetComponent<Renderer>().sharedMaterial = or;
        g.transform.position = new Vector3(x, y, z);
        g.transform.localScale = new Vector3(sx, sy, sz);
        g.transform.SetParent(groupe, true);
        return g.transform;
    }

    static void CreerOr()
    {
        string chemin = "Assets/_Reverie/Materials/Or.mat";
        or = AssetDatabase.LoadAssetAtPath<Material>(chemin);
        if (or != null) return;
        or = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        or.SetColor("_BaseColor", new Color(1f, 0.72f, 0.25f));
        or.SetFloat("_Metallic", 0.5f);
        or.SetFloat("_Smoothness", 0.7f);
        or.EnableKeyword("_EMISSION");
        or.SetColor("_EmissionColor", new Color(0.5f, 0.3f, 0.05f));
        AssetDatabase.CreateAsset(or, chemin);
    }
}