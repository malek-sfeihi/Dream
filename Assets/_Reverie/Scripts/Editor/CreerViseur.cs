using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class CreerViseur
{
    const string Chemin = "Assets/_Reverie/Materials/viseur.png";
    const int Taille = 128;

    [MenuItem("Reverie/Viseur magique (Chambre ou Jardin)")]
    static void Creer()
    {
        GameObject viseur = GameObject.Find("Viseur");
        if (viseur == null)
        {
            Debug.LogError("Viseur introuvable : ouvre la Chambre ou le Jardin.");
            return;
        }

        Image image = viseur.GetComponent<Image>();
        if (image == null)
        {
            Graphic ancien = viseur.GetComponent<Graphic>();
            if (ancien != null) Object.DestroyImmediate(ancien);
            image = viseur.AddComponent<Image>();
        }

        ViseurMagique script = viseur.GetComponent<ViseurMagique>();
        if (script == null) script = viseur.AddComponent<ViseurMagique>();
        script.image = image;
        script.distance = viseur.scene.name == "Jardin" ? 10f : 8f;

        image.sprite = Dessiner();
        image.type = Image.Type.Simple;
        image.color = script.couleurNormale;
        image.raycastTarget = false;
        viseur.transform.localScale = Vector3.one;
        viseur.GetComponent<RectTransform>().sizeDelta = new Vector2(44f, 44f);

        EditorUtility.SetDirty(image);
        EditorUtility.SetDirty(script);
        EditorSceneManager.MarkSceneDirty(viseur.scene);
        Debug.Log("Viseur magique prêt !");
    }

    static Sprite Dessiner()
    {
        Texture2D texture = new Texture2D(Taille, Taille, TextureFormat.RGBA32, false);
        for (int y = 0; y < Taille; y++)
        {
            for (int x = 0; x < Taille; x++)
            {
                float dx = Mathf.Abs(x + 0.5f - Taille * 0.5f);
                float dy = Mathf.Abs(y + 0.5f - Taille * 0.5f);
                float d = Mathf.Sqrt(dx * dx + dy * dy);

                float cercle = Mathf.Clamp01(3.5f - Mathf.Abs(d - 50f));
                float halo = 0.25f * Mathf.Clamp01(1f - Mathf.Abs(d - 50f) / 12f);
                float etoile = Mathf.Clamp01(
                    (1f - Mathf.Sqrt(dx / 30f) - Mathf.Sqrt(dy / 30f)) * 5f);

                float a = Mathf.Max(cercle, Mathf.Max(halo, etoile));
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        texture.Apply();
        File.WriteAllBytes(Chemin, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(Chemin);

        TextureImporter importeur = (TextureImporter)AssetImporter.GetAtPath(Chemin);
        importeur.textureType = TextureImporterType.Sprite;
        importeur.spriteImportMode = SpriteImportMode.Single;
        importeur.alphaIsTransparency = true;
        importeur.mipmapEnabled = true;
        importeur.textureCompression = TextureImporterCompression.Uncompressed;
        importeur.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(Chemin);
    }
}