using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class CadreTiges
{
    const int Largeur = 1600;
    const int Hauteur = 1000;
    const float DemiL = 750f;   // moitié de FondHistoire (1500)
    const float DemiH = 450f;   // moitié de FondHistoire (900)
    const float Rayon = 60f;    // arrondi des coins
    const string Chemin = "Assets/_Reverie/Materials/cadre_tiges.png";

    static Color[] pixels;

    [MenuItem("Reverie/Cadre de tiges (Menu)")]
    static void Creer()
    {
        MenuPrincipal menu = Object.FindAnyObjectByType<MenuPrincipal>(FindObjectsInactive.Include);
        if (menu == null || menu.panneauHistoire == null)
        {
            Debug.LogError("Ouvre la scène Menu et vérifie la case Panneau Histoire du Canvas.");
            return;
        }

        Dessiner();
        Sprite sprite = Enregistrer();

        Transform panneau = menu.panneauHistoire.transform;
        Transform ancien = panneau.Find("CadreTiges");
        if (ancien != null) Object.DestroyImmediate(ancien.gameObject);

        GameObject cadre = new GameObject("CadreTiges", typeof(RectTransform), typeof(Image));
        cadre.layer = panneau.gameObject.layer;
        cadre.transform.SetParent(panneau, false);

        RectTransform rect = cadre.GetComponent<RectTransform>();
        RectTransform fond = panneau.Find("FondHistoire") as RectTransform;
        if (fond != null)
        {
            rect.anchorMin = fond.anchorMin;
            rect.anchorMax = fond.anchorMax;
            rect.pivot = fond.pivot;
            rect.anchoredPosition = fond.anchoredPosition;
            cadre.transform.SetSiblingIndex(fond.GetSiblingIndex() + 1);
        }
        else
        {
            cadre.transform.SetSiblingIndex(0);
        }
        rect.sizeDelta = new Vector2(Largeur, Hauteur);

        Image image = cadre.GetComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;   // ne bloque pas le bouton

        EditorSceneManager.MarkSceneDirty(cadre.scene);
        Debug.Log("Cadre de tiges créé !");
    }

    static void Dessiner()
    {
        pixels = new Color[Largeur * Hauteur];

        Color vertClair = new Color32(0x6F, 0xD6, 0xAE, 255);
        Color vertFonce = new Color32(0x3A, 0x8F, 0x7E, 255);
        Color rose = new Color32(0xFF, 0x8F, 0xE0, 255);
        Color violet = new Color32(0xB5, 0x8C, 0xFF, 255);
        Color dore = new Color32(0xFF, 0xE9, 0xA8, 255);

        float coteL = 2f * (DemiL - Rayon);
        float coteH = 2f * (DemiH - Rayon);
        float arc = Mathf.PI * 0.5f * Rayon;
        float tour = 2f * (coteL + coteH) + 4f * arc;
        const int vagues = 26;

        // Les deux tiges entrelacées
        for (float s = 0f; s < tour; s += 1f)
        {
            Point(s, out Vector2 p, out Vector2 n);
            float decalage = 14f * Mathf.Sin(2f * Mathf.PI * vagues * s / tour);
            Disque(p - n * decalage, 4f, vertFonce, 1.5f);
            Disque(p + n * decalage, 4.5f, vertClair, 1.5f);
        }

        // Les feuilles
        for (int i = 0; i < vagues * 2; i++)
        {
            float s = (i + 0.5f) * tour / (vagues * 2);
            Point(s, out Vector2 p, out Vector2 n);
            Vector2 t = new Vector2(-n.y, n.x);
            float cote = (i % 2 == 0) ? 1f : -1f;

            Feuille(p + n * 14f * cote, (n * cote + t * 0.6f).normalized, 30f, vertClair);
            Feuille(p - n * 14f * cote, (-n * cote + t * 0.6f).normalized, 24f, vertFonce);

            // Une lueur dorée de temps en temps
            if (i % 4 == 1)
            {
                Color lueur = dore;
                lueur.a = 0.4f;
                Disque(p, 16f, lueur, 16f);
                Disque(p, 4f, dore, 1.5f);
            }
        }

        // Les fleurs : milieux des côtés et coins
        float debut = 0f;
        for (int i = 0; i < 4; i++)
        {
            float cote = (i % 2 == 0) ? coteL : coteH;
            Point(debut + cote * 0.5f, out Vector2 milieu, out _);
            Point(debut + cote + arc * 0.5f, out Vector2 coin, out _);
            Fleur(milieu, 15f, 11f, violet, dore);
            Fleur(coin, 22f, 16f, rose, dore);
            debut += cote + arc;
        }
    }

    // Donne un point du contour et la direction vers l'extérieur
    static void Point(float s, out Vector2 position, out Vector2 normale)
    {
        Vector2 centre = new Vector2(Largeur * 0.5f, Hauteur * 0.5f);
        float x = DemiL - Rayon;
        float y = DemiH - Rayon;
        float arc = Mathf.PI * 0.5f * Rayon;

        Vector2[] directions = { Vector2.right, Vector2.up, Vector2.left, Vector2.down };
        Vector2[] coins =
        {
            new Vector2(x, -y), new Vector2(x, y),
            new Vector2(-x, y), new Vector2(-x, -y)
        };

        for (int i = 0; i < 4; i++)
        {
            float cote = (i % 2 == 0) ? 2f * x : 2f * y;
            Vector2 t = directions[i];
            Vector2 n = new Vector2(t.y, -t.x);

            if (s <= cote)
            {
                normale = n;
                position = centre + coins[(i + 3) % 4] + n * Rayon + t * s;
                return;
            }
            s -= cote;

            if (s <= arc || i == 3)
            {
                float angle = Mathf.Min(s, arc) / Rayon;
                normale = n * Mathf.Cos(angle) + t * Mathf.Sin(angle);
                position = centre + coins[i] + normale * Rayon;
                return;
            }
            s -= arc;
        }

        position = centre;
        normale = Vector2.up;
    }

    static void Feuille(Vector2 depart, Vector2 direction, float longueur, Color couleur)
    {
        for (float d = 0f; d <= longueur; d += 1f)
        {
            float rayon = 1f + 7f * Mathf.Sin(Mathf.PI * d / longueur);
            Disque(depart + direction * d, rayon, couleur, 1.5f);
        }
    }

    static void Fleur(Vector2 centre, float distance, float rayon, Color petale, Color coeur)
    {
        Color lueur = petale;
        lueur.a = 0.35f;
        Disque(centre, distance + rayon + 12f, lueur, distance + rayon + 12f);

        for (int i = 0; i < 5; i++)
        {
            float angle = Mathf.PI * 0.5f + i * 2f * Mathf.PI / 5f;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Disque(centre + direction * distance, rayon, petale, 2f);
        }
        Disque(centre, rayon * 0.75f, coeur, 2f);
    }

    static void Disque(Vector2 centre, float rayon, Color couleur, float douceur)
    {
        int x0 = Mathf.Max(0, Mathf.FloorToInt(centre.x - rayon));
        int x1 = Mathf.Min(Largeur - 1, Mathf.CeilToInt(centre.x + rayon));
        int y0 = Mathf.Max(0, Mathf.FloorToInt(centre.y - rayon));
        int y1 = Mathf.Min(Hauteur - 1, Mathf.CeilToInt(centre.y + rayon));

        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), centre);
                float a = Mathf.Clamp01((rayon - d) / douceur) * couleur.a;
                if (a <= 0f) continue;

                Color fond = pixels[y * Largeur + x];
                float reste = fond.a * (1f - a);
                float total = a + reste;
                Color resultat = (couleur * a + fond * reste) / total;
                resultat.a = total;
                pixels[y * Largeur + x] = resultat;
            }
        }
    }

    static Sprite Enregistrer()
    {
        Texture2D texture = new Texture2D(Largeur, Hauteur, TextureFormat.RGBA32, false);
        texture.SetPixels(pixels);
        texture.Apply();

        Directory.CreateDirectory(Path.GetDirectoryName(Chemin));
        File.WriteAllBytes(Chemin, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(Chemin);

        TextureImporter importeur = (TextureImporter)AssetImporter.GetAtPath(Chemin);
        importeur.textureType = TextureImporterType.Sprite;
        importeur.spriteImportMode = SpriteImportMode.Single;
        importeur.alphaIsTransparency = true;
        importeur.mipmapEnabled = false;
        importeur.maxTextureSize = 2048;
        importeur.textureCompression = TextureImporterCompression.Uncompressed;
        importeur.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(Chemin);
    }
}