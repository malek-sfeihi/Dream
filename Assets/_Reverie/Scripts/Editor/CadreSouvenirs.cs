using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class CadreSouvenirs
{
    const int Largeur = 1300;
    const int Hauteur = 320;
    const float DemiL = 600f;
    const float DemiH = 110f;
    const float Rayon = 40f;
    const string Chemin = "Assets/_Reverie/Materials/cadre_souvenir.png";

    static Color[] pixels;

    [MenuItem("Reverie/Cadre des souvenirs (Chambre ou Jardin)")]
    static void Creer()
    {
        GameObject objetTexte = GameObject.Find("TexteSouvenir");
        if (objetTexte == null)
        {
            Debug.LogError("TexteSouvenir introuvable : place d'abord les souvenirs dans cette scène.");
            return;
        }

        Dessiner();
        Sprite sprite = Enregistrer();

        Transform parent = objetTexte.transform.parent;
        Transform ancien = parent.Find("CadreSouvenir");
        if (ancien != null) Object.DestroyImmediate(ancien.gameObject);

        GameObject cadre = new GameObject("CadreSouvenir",
            typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        cadre.layer = objetTexte.layer;
        cadre.transform.SetParent(parent, false);
        cadre.transform.SetSiblingIndex(objetTexte.transform.GetSiblingIndex());

        RectTransform source = objetTexte.GetComponent<RectTransform>();
        RectTransform rect = cadre.GetComponent<RectTransform>();
        rect.anchorMin = source.anchorMin;
        rect.anchorMax = source.anchorMax;
        rect.pivot = source.pivot;
        rect.anchoredPosition = source.anchoredPosition;
        rect.sizeDelta = new Vector2(Largeur, Hauteur);

        Image image = cadre.GetComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;

        CanvasGroup groupe = cadre.GetComponent<CanvasGroup>();
        groupe.alpha = 0f;
        groupe.blocksRaycasts = false;

        CadreTexte lien = cadre.AddComponent<CadreTexte>();
        lien.texte = objetTexte.GetComponent<TMP_Text>();
        lien.groupe = groupe;

        EditorSceneManager.MarkSceneDirty(cadre.scene);
        Debug.Log("Cadre des souvenirs créé !");
    }

    static void Dessiner()
    {
        pixels = new Color[Largeur * Hauteur];

        Color vertClair = new Color32(0x6F, 0xD6, 0xAE, 255);
        Color vertFonce = new Color32(0x3A, 0x8F, 0x7E, 255);
        Color rose = new Color32(0xFF, 0x8F, 0xE0, 255);
        Color violet = new Color32(0xB5, 0x8C, 0xFF, 255);
        Color dore = new Color32(0xFF, 0xE9, 0xA8, 255);

        // Le fond violet sombre, avec des coins arrondis
        Color fond = new Color32(0x14, 0x0A, 0x2E, 215);
        for (int y = 0; y < Hauteur; y++)
        {
            for (int x = 0; x < Largeur; x++)
            {
                float dx = Mathf.Max(Mathf.Abs(x - Largeur * 0.5f) - (DemiL - Rayon), 0f);
                float dy = Mathf.Max(Mathf.Abs(y - Hauteur * 0.5f) - (DemiH - Rayon), 0f);
                float dedans = Mathf.Clamp01(Rayon - Mathf.Sqrt(dx * dx + dy * dy));
                Color c = fond;
                c.a *= dedans;
                pixels[y * Largeur + x] = c;
            }
        }

        float coteL = 2f * (DemiL - Rayon);
        float coteH = 2f * (DemiH - Rayon);
        float arc = Mathf.PI * 0.5f * Rayon;
        float tour = 2f * (coteL + coteH) + 4f * arc;
        const int vagues = 18;

        // Les deux tiges
        for (float s = 0f; s < tour; s += 1f)
        {
            Point(s, out Vector2 p, out Vector2 n);
            float decalage = 10f * Mathf.Sin(2f * Mathf.PI * vagues * s / tour);
            Disque(p - n * decalage, 3f, vertFonce, 1.5f);
            Disque(p + n * decalage, 3.5f, vertClair, 1.5f);
        }

        // Les feuilles et les lueurs
        for (int i = 0; i < vagues * 2; i++)
        {
            Point((i + 0.5f) * tour / (vagues * 2), out Vector2 p, out Vector2 n);
            Vector2 t = new Vector2(-n.y, n.x);
            float cote = (i % 2 == 0) ? 1f : -1f;
            Feuille(p + n * 10f * cote, (n * cote + t * 0.6f).normalized, 23f, vertClair);
            Feuille(p - n * 10f * cote, (-n * cote + t * 0.6f).normalized, 18f, vertFonce);

            if (i % 4 == 1)
            {
                Color lueur = dore;
                lueur.a = 0.4f;
                Disque(p, 13f, lueur, 13f);
                Disque(p, 3f, dore, 1.5f);
            }
        }

        // Fleurs : coins, milieu du haut et du bas
        float debut = 0f;
        for (int i = 0; i < 4; i++)
        {
            float cote = (i % 2 == 0) ? coteL : coteH;
            Point(debut + cote + arc * 0.5f, out Vector2 coin, out _);
            Fleur(coin, 16f, 12f, rose, dore);
            if (i % 2 == 0)
            {
                Point(debut + cote * 0.5f, out Vector2 milieu, out _);
                Fleur(milieu, 12f, 9f, violet, dore);
            }
            debut += cote + arc;
        }
    }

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
            Disque(depart + direction * d,
                1f + 5f * Mathf.Sin(Mathf.PI * d / longueur), couleur, 1.5f);
    }

    static void Fleur(Vector2 centre, float distance, float rayon, Color petale, Color coeur)
    {
        Color lueur = petale;
        lueur.a = 0.35f;
        Disque(centre, distance + rayon + 10f, lueur, distance + rayon + 10f);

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

                Color dessous = pixels[y * Largeur + x];
                float reste = dessous.a * (1f - a);
                float total = a + reste;
                Color resultat = (couleur * a + dessous * reste) / total;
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