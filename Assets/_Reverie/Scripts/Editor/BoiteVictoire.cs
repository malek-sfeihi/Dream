using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class BoiteVictoire
{
    static Transform groupe;

    [MenuItem("Reverie/Boite de la victoire")]
    static void Creer()
    {
        if (SceneManager.GetActiveScene().name != "Victoire")
        {
            Debug.LogError("Ouvre d'abord la scène Victoire");
            return;
        }
        GameObject ancien = GameObject.Find("BoiteMusique");
        if (ancien != null) Object.DestroyImmediate(ancien);

        Material bois = Mat("BoiteBois", new Color(0.36f, 0.16f, 0.42f), 0f);
        Material or = Mat("OrBoite", new Color(1f, 0.72f, 0.25f), 0.25f);
        Material velours = Mat("BoiteVelours", new Color(0.75f, 0.25f, 0.5f), 0f);
        Material miroir = Mat("BoiteMiroir", new Color(0.75f, 0.7f, 1f), 0.15f);
        Material peau = Mat("MalekPeau", new Color(0.93f, 0.7f, 0.55f), 0f);
        Material cheveux = Mat("MalekCheveux", new Color(0.16f, 0.08f, 0.07f), 0f);
        Material robe = Mat("MalekRobe", new Color(0.8f, 0.7f, 1f), 0.2f);

        Transform boite = new GameObject("BoiteMusique").transform;
        groupe = boite;

        // La boite
        P(PrimitiveType.Cube, bois, 0, 0.35f, 0, 1.6f, 0.7f, 1.1f);
        P(PrimitiveType.Cube, or, 0, 0.03f, 0, 1.68f, 0.06f, 1.18f);
        P(PrimitiveType.Cube, or, 0, 0.7f, 0, 1.68f, 0.05f, 1.18f);
        P(PrimitiveType.Cube, velours, 0, 0.73f, 0, 1.5f, 0.02f, 1f);
        P(PrimitiveType.Cube, bois, 0, 1.15f, 0.62f, 1.6f, 0.9f, 0.08f, 15);
        P(PrimitiveType.Cube, miroir, 0, 1.15f, 0.57f, 1.4f, 0.72f, 0.02f, 15);

        // Le cylindre et la cle retrouves
        P(PrimitiveType.Cube, or, 0, 0.36f, -0.55f, 0.95f, 0.34f, 0.04f);
        P(PrimitiveType.Cylinder, or, 0, 0.36f, -0.57f, 0.2f, 0.36f, 0.2f, 0, 90);
        P(PrimitiveType.Cylinder, or, 0.93f, 0.4f, 0, 0.06f, 0.15f, 0.06f, 0, 90);
        P(PrimitiveType.Sphere, or, 1.12f, 0.4f, -0.1f, 0.07f, 0.2f, 0.2f);
        P(PrimitiveType.Sphere, or, 1.12f, 0.4f, 0.1f, 0.07f, 0.2f, 0.2f);

        // Malek
        Transform malek = new GameObject("Malek").transform;
        groupe = malek;
        P(PrimitiveType.Cylinder, peau, -0.05f, 0.07f, 0, 0.05f, 0.07f, 0.05f);
        P(PrimitiveType.Cylinder, peau, 0.05f, 0.07f, 0, 0.05f, 0.07f, 0.05f);
        P(PrimitiveType.Capsule, robe, 0, 0.66f, 0, 0.15f, 0.1f, 0.12f);
        P(PrimitiveType.Capsule, peau, -0.16f, 0.82f, 0, 0.045f, 0.13f, 0.045f, 0, 45);
        P(PrimitiveType.Capsule, peau, 0.16f, 0.82f, 0, 0.045f, 0.13f, 0.045f, 0, -45);
        P(PrimitiveType.Sphere, peau, 0, 0.86f, 0, 0.24f, 0.24f, 0.24f);
        P(PrimitiveType.Sphere, cheveux, 0, 0.89f, 0.03f, 0.27f, 0.27f, 0.27f);
        P(PrimitiveType.Capsule, cheveux, 0, 0.74f, 0.09f, 0.2f, 0.17f, 0.1f);
        P(PrimitiveType.Sphere, cheveux, -0.045f, 0.85f, -0.112f, 0.028f, 0.035f, 0.028f);
        P(PrimitiveType.Sphere, cheveux, 0.045f, 0.85f, -0.112f, 0.028f, 0.035f, 0.028f);

        GameObject jupe = new GameObject("Jupe");
        jupe.AddComponent<MeshFilter>().sharedMesh = Jupe();
        jupe.AddComponent<MeshRenderer>().sharedMaterial = robe;
        jupe.transform.position = new Vector3(0, 0.12f, 0);
        jupe.transform.SetParent(malek, true);

        malek.position = new Vector3(0, 0.74f, -0.05f);
        malek.SetParent(boite, true);
        Flotter danse = malek.gameObject.AddComponent<Flotter>();
        danse.hauteur = 0.03f;
        danse.vitesse = 2f;
        danse.rotation = 45f;

        Light l = new GameObject("Lueur").AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(1f, 0.8f, 0.5f);
        l.intensity = 2f;
        l.range = 5f;
        l.transform.position = new Vector3(0.6f, 1.9f, -1.2f);
        l.transform.SetParent(boite, true);

        // Camera et ciel
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0, 1.9f, -3.6f);
            cam.transform.LookAt(new Vector3(0, 0.95f, 0));
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        }
        foreach (string id in AssetDatabase.FindAssets("CielReve t:Material"))
            RenderSettings.skybox = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(id));
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.5f, 0.35f, 0.65f);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Boîte à musique créée !");
    }

    static void P(PrimitiveType type, Material m, float x, float y, float z,
                  float sx, float sy, float sz, float rx = 0, float rz = 0)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.GetComponent<Renderer>().sharedMaterial = m;
        g.transform.position = new Vector3(x, y, z);
        g.transform.rotation = Quaternion.Euler(rx, 0, rz);
        g.transform.localScale = new Vector3(sx, sy, sz);
        g.transform.SetParent(groupe, true);
    }

    static Material Mat(string nom, Color couleur, float lueur)
    {
        string chemin = "Assets/_Reverie/Materials/" + nom + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(chemin);
        if (m != null) return m;
        m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.SetColor("_BaseColor", couleur);
        if (lueur > 0f)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", couleur * lueur);
        }
        AssetDatabase.CreateAsset(m, chemin);
        return m;
    }

    static Mesh Jupe()
    {
        string chemin = "Assets/_Reverie/Models/JupeMalek.asset";
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(chemin);
        if (mesh != null) return mesh;

        const int n = 24;
        Vector3[] points = new Vector3[(n + 1) * 2];
        int[] triangles = new int[n * 6];
        for (int i = 0; i <= n; i++)
        {
            float a = i * Mathf.PI * 2f / n;
            Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            points[i * 2] = d * 0.26f;
            points[i * 2 + 1] = d * 0.07f + Vector3.up * 0.5f;
        }
        for (int i = 0; i < n; i++)
        {
            int p = i * 2, t = i * 6;
            triangles[t] = p; triangles[t + 1] = p + 1; triangles[t + 2] = p + 2;
            triangles[t + 3] = p + 2; triangles[t + 4] = p + 1; triangles[t + 5] = p + 3;
        }
        mesh = new Mesh();
        mesh.vertices = points;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        AssetDatabase.CreateAsset(mesh, chemin);
        return mesh;
    }
}