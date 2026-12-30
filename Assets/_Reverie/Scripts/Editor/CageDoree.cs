using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class CageDoree
{
    static Transform groupe;
    static Material or;

    [MenuItem("Reverie/Cage doree")]
    static void Creer()
    {
        GameObject cage = GameObject.Find("Cage");
        or = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Reverie/Materials/Or.mat");
        if (cage == null || or == null)
        {
            Debug.LogError("Ouvre Jardin (Cage ou matériau Or introuvable)");
            return;
        }

        Transform ancien = cage.transform.Find("Barreaux");
        if (ancien != null) Object.DestroyImmediate(ancien.gameObject);

        // Le bloc reste solide mais devient invisible
        cage.GetComponent<MeshRenderer>().enabled = false;
        groupe = new GameObject("Barreaux").transform;

        const int n = 12;
        const float rayon = 0.6f;
        Vector3 sommet = new Vector3(0, 2.7f, 0);

        for (int i = 0; i < n; i++)
        {
            Vector3 a = Rond(i, n, rayon);
            Vector3 b = Rond(i + 1, n, rayon);
            Vector3 c = Rond(i, n, rayon * 0.65f);

            // Barreau vertical, puis dome en deux morceaux
            Barre(a, a + Vector3.up * 2f, 0.035f);
            Barre(a + Vector3.up * 2f, c + Vector3.up * 2.45f, 0.035f);
            Barre(c + Vector3.up * 2.45f, sommet, 0.035f);

            // Cercles
            foreach (float y in new float[] { 0.04f, 1f, 2f })
                Barre(a + Vector3.up * y, b + Vector3.up * y, 0.055f);
        }

        Boule(sommet, 0.16f);
        Boule(sommet + Vector3.up * 0.13f, 0.09f);

        Vector3 p = cage.transform.position;
        float sol = p.y - cage.transform.localScale.y / 2f;
        groupe.position = new Vector3(p.x, sol, p.z);
        groupe.SetParent(cage.transform, true);

        EditorSceneManager.MarkSceneDirty(cage.scene);
        Debug.Log("Cage dorée créée !");
    }

    static Vector3 Rond(int i, int n, float r)
    {
        float a = i * Mathf.PI * 2f / n;
        return new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r);
    }

    static void Barre(Vector3 a, Vector3 b, float epaisseur)
    {
        Transform t = Piece(PrimitiveType.Cylinder);
        t.position = (a + b) / 2f;
        t.up = (b - a).normalized;
        t.localScale = new Vector3(epaisseur, Vector3.Distance(a, b) / 2f, epaisseur);
        t.SetParent(groupe, true);
    }

    static void Boule(Vector3 position, float taille)
    {
        Transform t = Piece(PrimitiveType.Sphere);
        t.position = position;
        t.localScale = Vector3.one * taille;
        t.SetParent(groupe, true);
    }

    static Transform Piece(PrimitiveType type)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.GetComponent<Renderer>().sharedMaterial = or;
        return g.transform;
    }
}