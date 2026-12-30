using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class SouvenirsFeeriques
{
    const string Dossier = "Assets/_Reverie/Materials/";
    const int Largeur = 1500;
    const int Hauteur = 460;

    static Color[] pixels;

    [MenuItem("Reverie/Papillons et nuage (Chambre ou Jardin)")]
    static void Creer()
    {
        Souvenir[] souvenirs = Object.FindObjectsByType<Souvenir>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);
        GameObject texte = GameObject.Find("TexteSouvenir");
        GameObject cadre = GameObject.Find("CadreSouvenir");
        if (souvenirs.Length == 0 || texte == null || cadre == null)
        {
            Debug.LogError("Souvenirs, TexteSouvenir ou CadreSouvenir introuvable dans cette scène.");
            return;
        }
        bool chambre = texte.scene.name == "Chambre";

        // 1. Le nuage
        texte.transform.localScale = Vector3.one;
        cadre.transform.localScale = Vector3.one;
        DessinerNuage();
        cadre.GetComponent<Image>().sprite = Enregistrer();
        cadre.GetComponent<RectTransform>().sizeDelta = new Vector2(Largeur, Hauteur);

        // 2. Les papillons
        Mesh aile = CreerAile();
        Material[] couleurs =
        {
            Materiau("Papillon_Or", new Color(2.2f, 1.6f, 0.6f)),
            Materiau("Papillon_Rose", new Color(2.1f, 0.8f, 1.7f)),
            Materiau("Papillon_Violet", new Color(1.2f, 0.9f, 2.3f))
        };

        foreach (Souvenir s in souvenirs)
        {
            Transformer(s.bille, 0.2f, aile, couleurs[0], true);
            for (int i = 0; i < s.eclats.Length; i++)
                Transformer(s.eclats[i], 0.11f, aile, couleurs[i % 3], false);

            // Dans la Chambre, on enlève la fleur sous le papillon
            if (chambre)
            {
                List<GameObject> aEnlever = new List<GameObject>();
                foreach (Transform t in s.transform)
                    if (t.name != "Lueur" && t.name != "Bille" && !t.name.StartsWith("Eclat"))
                        aEnlever.Add(t.gameObject);
                foreach (GameObject g in aEnlever) Object.DestroyImmediate(g);
            }
        }

        // 3. Moins de plantes au milieu de la Chambre
        if (chambre) Alleger(souvenirs[0].transform.root);

        EditorSceneManager.MarkSceneDirty(texte.scene);
        Debug.Log("Papillons et nuage prêts !");
    }

    static void Alleger(Transform racine)
    {
        Transform decor = null;
        foreach (Transform t in racine.GetComponentsInChildren<Transform>(true))
            if (t.name == "DecorFeerique") decor = t;
        if (decor == null) return;

        List<GameObject> aEnlever = new List<GameObject>();
        foreach (Transform t in decor)
        {
            Renderer r = t.GetComponentInChildren<Renderer>(true);
            if (r == null) continue;
            Vector3 c = r.bounds.center;
            if (Mathf.Abs(c.x) < 4f && Mathf.Abs(c.z) < 4f) aEnlever.Add(t.gameObject);
        }
        foreach (GameObject g in aEnlever) Object.DestroyImmediate(g);
    }

    static void Transformer(Transform objet, float taille, Mesh aile, Material m, bool surPlace)
    {
        MeshRenderer rendu = objet.GetComponent<MeshRenderer>();
        if (rendu != null) Object.DestroyImmediate(rendu);
        MeshFilter filtre = objet.GetComponent<MeshFilter>();
        if (filtre != null) Object.DestroyImmediate(filtre);
        for (int i = objet.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(objet.GetChild(i).gameObject);

        objet.localScale = Vector3.one * taille;
        Papillon p = objet.GetComponent<Papillon>();
        if (p == null) p = objet.gameObject.AddComponent<Papillon>();
        p.volSurPlace = surPlace;
        p.aileDroite = Aile("AileDroite", objet, aile, m, 1f);
        p.aileGauche = Aile("AileGauche", objet, aile, m, -1f);
        EditorUtility.SetDirty(p);
    }

    static Transform Aile(string nom, Transform parent, Mesh mesh, Material m, float cote)
    {
        GameObject a = new GameObject(nom, typeof(MeshFilter), typeof(MeshRenderer));
        a.transform.SetParent(parent, false);
        a.transform.localScale = new Vector3(cote, 1f, 1f);
        a.GetComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer r = a.GetComponent<MeshRenderer>();
        r.sharedMaterial = m;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return a.transform;
    }

    static Mesh CreerAile()
    {
        string chemin = Dossier + "aile_papillon.asset";
        Mesh existant = AssetDatabase.LoadAssetAtPath<Mesh>(chemin);
        if (existant != null) return existant;

        // Contour de l'aile (x, z), autour du premier point
        Vector2[] c =
        {
            new Vector2(0.3f, 0.05f),
            new Vector2(0f, 0.05f), new Vector2(0.25f, 0.45f), new Vector2(0.6f, 0.7f),
            new Vector2(0.9f, 0.65f), new Vector2(0.95f, 0.4f), new Vector2(0.75f, 0.1f),
            new Vector2(0.45f, -0.02f), new Vector2(0.65f, -0.2f), new Vector2(0.65f, -0.5f),
            new Vector2(0.45f, -0.68f), new Vector2(0.2f, -0.5f), new Vector2(0f, -0.1f)
        };
        Vector3[] points = new Vector3[c.Length];
        for (int i = 0; i < c.Length; i++) points[i] = new Vector3(c[i].x, 0f, c[i].y);

        List<int> triangles = new List<int>();
        for (int i = 1; i < c.Length; i++)
        {
            int suivant = (i == c.Length - 1) ? 1 : i + 1;
            triangles.AddRange(new[] { 0, i, suivant });
            triangles.AddRange(new[] { 0, suivant, i });   // visible des deux côtés
        }

        Mesh mesh = new Mesh();
        mesh.vertices = points;
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh, chemin);
        return mesh;
    }

    static Material Materiau(string nom, Color couleur)
    {
        string chemin = Dossier + nom + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(chemin);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(m, chemin);
        }
        m.SetColor("_BaseColor", couleur);
        EditorUtility.SetDirty(m);
        return m;
    }

    static void DessinerNuage()
    {
        pixels = new Color[Largeur * Hauteur];
        Color bas = new Color32(0x22, 0x10, 0x48, 235);
        Color haut = new Color32(0x5A, 0x34, 0x96, 235);
        Color halo = new Color32(0xC7, 0x9B, 0xFF, 255);
        Color dore = new Color32(0xFF, 0xE2, 0x94, 255);

        // Bosses du nuage : x, y, rayon (depuis le centre)
        Vector3[] bosses =
        {
            new Vector3(-430f, 60f, 75f), new Vector3(-250f, 75f, 90f),
            new Vector3(-60f, 80f, 95f), new Vector3(120f, 72f, 85f),
            new Vector3(290f, 78f, 92f), new Vector3(450f, 55f, 72f),
            new Vector3(-360f, -65f, 62f), new Vector3(-150f, -72f, 72f),
            new Vector3(70f, -68f, 66f), new Vector3(270f, -72f, 72f),
            new Vector3(430f, -58f, 58f)
        };

        for (int y = 0; y < Hauteur; y++)
        {
            for (int x = 0; x < Largeur; x++)
            {
                Vector2 p = new Vector2(x - Largeur * 0.5f, y - Hauteur * 0.5f);

                // Distance au bord du nuage (négative à l'intérieur)
                float dx = Mathf.Max(Mathf.Abs(p.x) - 505f, 0f);
                float d = Mathf.Sqrt(dx * dx + p.y * p.y) - 95f;
                foreach (Vector3 b in bosses)
                    d = Mathf.Min(d, Vector2.Distance(p, new Vector2(b.x, b.y)) - b.z);

                if (d > 0f && d < 36f)
                {
                    float force = 1f - d / 36f;
                    Color h = halo;
                    h.a = 0.45f * force * force;
                    Mettre(x, y, h);
                }
                Color fond = Color.Lerp(bas, haut, Mathf.InverseLerp(-140f, 170f, p.y));
                fond.a *= Mathf.Clamp01(0.5f - d);
                Mettre(x, y, fond);

                Color ligne = dore;
                ligne.a = Mathf.Clamp01(2.2f - Mathf.Abs(d + 3f));
                Mettre(x, y, ligne);
            }
        }

        Lune(new Vector2(-570f, 110f), 50f, dore);
        Etincelle(new Vector2(580f, 120f), 30f, dore);
        Etincelle(new Vector2(510f, 165f), 16f, Color.white);
        Etincelle(new Vector2(-460f, 175f), 18f, Color.white);
        Etincelle(new Vector2(630f, -70f), 18f, Color.white);
        Etincelle(new Vector2(-620f, -70f), 24f, dore);
        Etincelle(new Vector2(-520f, -140f), 14f, Color.white);
        Etincelle(new Vector2(530f, -140f), 22f, dore);
    }

    static void Lune(Vector2 centre, float rayon, Color couleur)
    {
        Vector2 creux = centre + new Vector2(20f, 12f);
        Parcourir(centre, rayon + 30f, (x, y, p) =>
        {
            float d = Vector2.Distance(p, centre);
            Color h = couleur;
            h.a = 0.3f * Mathf.Clamp01(1f - d / (rayon + 30f));
            Mettre(x, y, h);

            Color c = couleur;
            c.a = Mathf.Clamp01(rayon - d)
                * Mathf.Clamp01(Vector2.Distance(p, creux) - rayon * 0.85f);
            Mettre(x, y, c);
        });
    }

    // Étoile fine à quatre branches
    static void Etincelle(Vector2 centre, float rayon, Color couleur)
    {
        Parcourir(centre, rayon, (x, y, p) =>
        {
            float u = Mathf.Abs(p.x - centre.x) / rayon;
            float v = Mathf.Abs(p.y - centre.y) / rayon;
            Color c = couleur;
            c.a = Mathf.Clamp01((1f - Mathf.Sqrt(u) - Mathf.Sqrt(v)) * 5f);
            Mettre(x, y, c);
        });
    }

    static void Parcourir(Vector2 centre, float rayon, System.Action<int, int, Vector2> action)
    {
        Vector2 milieu = new Vector2(Largeur * 0.5f, Hauteur * 0.5f);
        int x0 = Mathf.Max(0, Mathf.FloorToInt(centre.x + milieu.x - rayon));
        int x1 = Mathf.Min(Largeur - 1, Mathf.CeilToInt(centre.x + milieu.x + rayon));
        int y0 = Mathf.Max(0, Mathf.FloorToInt(centre.y + milieu.y - rayon));
        int y1 = Mathf.Min(Hauteur - 1, Mathf.CeilToInt(centre.y + milieu.y + rayon));
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
                action(x, y, new Vector2(x, y) - milieu);
    }

    static void Mettre(int x, int y, Color couleur)
    {
        if (couleur.a <= 0f) return;
        Color dessous = pixels[y * Largeur + x];
        float reste = dessous.a * (1f - couleur.a);
        float total = couleur.a + reste;
        Color resultat = (couleur * couleur.a + dessous * reste) / total;
        resultat.a = total;
        pixels[y * Largeur + x] = resultat;
    }

    static Sprite Enregistrer()
    {
        string chemin = Dossier + "nuage_souvenir.png";
        Texture2D texture = new Texture2D(Largeur, Hauteur, TextureFormat.RGBA32, false);
        texture.SetPixels(pixels);
        texture.Apply();
        File.WriteAllBytes(chemin, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(chemin);

        TextureImporter importeur = (TextureImporter)AssetImporter.GetAtPath(chemin);
        importeur.textureType = TextureImporterType.Sprite;
        importeur.spriteImportMode = SpriteImportMode.Single;
        importeur.alphaIsTransparency = true;
        importeur.mipmapEnabled = false;
        importeur.maxTextureSize = 2048;
        importeur.textureCompression = TextureImporterCompression.Uncompressed;
        importeur.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(chemin);
    }
}