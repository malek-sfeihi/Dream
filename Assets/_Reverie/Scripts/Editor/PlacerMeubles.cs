using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class PlacerMeubles
{
    const float Mur = 4.85f; // limite intérieure de la pièce

    [MenuItem("Reverie/Placer les meubles")]
    static void ToutPlacer()
    {
        GameObject decor = GameObject.Find("Decor");
        if (decor == null) { Debug.LogError("Objet Decor introuvable"); return; }
        Transform d = decor.transform;

        // nom, rotation, taille, taille = hauteur ?, x, z, posé sur
        Placer(d, "bedSingle", 180, 2.4f, false, -5, -5);
        Placer(d, "sideTable", 0, 0.6f, true, -3, -5);
        Placer(d, "lampRoundTable", 0, 0.5f, true, 0, 0, "sideTable");
        Placer(d, "bookcaseOpen", 180, 2f, true, 1.2f, -5);
        Placer(d, "desk", 180, 0.8f, true, 3.6f, -5);
        Placer(d, "books", 0, 0.25f, true, -0.5f, 0, "desk");
        Placer(d, "laptop", 180, 0.45f, false, 0, 0, "desk");
        Placer(d, "lampSquareTable", 0, 0.5f, true, 0.5f, 0, "desk");
        Placer(d, "plantSmall1", 0, 0.2f, true, -0.25f, 0, "sideTable");
        Placer(d, "trashcan", 0, 0.4f, true, 2.3f, -4.6f);
        Placer(d, "rugRectangle", 0, 2f, false, 3.6f, -3.6f);
        Placer(d, "chairDesk", 0, 1f, true, 3.6f, -3.7f);
        Placer(d, "pottedPlant", 0, 1.2f, true, -5, 5);
        Placer(d, "lampRoundFloor", 0, 1.8f, true, 5, 5);
        Placer(d, "rugRound", 0, 3f, false, 0, 0);

        // Le tapis ne doit pas gêner la marche
        Transform tapis = d.Find("rugRound");
        if (tapis != null)
            foreach (Collider c in tapis.GetComponentsInChildren<Collider>())
                c.enabled = false;

        EditorSceneManager.MarkSceneDirty(decor.scene);
        Debug.Log("Meubles placés !");
    }

    static void Placer(Transform decor, string nom, float rotation, float taille,
                       bool parHauteur, float x, float z, string support = null)
    {
        Transform t = decor.Find(nom);
        if (t == null) { Debug.LogWarning("Meuble introuvable : " + nom); return; }
        Undo.RecordObject(t, "Placer les meubles");

        // Rotation puis taille
        t.localRotation = Quaternion.Euler(0, rotation, 0);
        Bounds b = Limites(t);
        float actuelle = parHauteur ? b.size.y : Mathf.Max(b.size.x, b.size.z);
        if (actuelle <= 0f) return;
        t.localScale *= taille / actuelle;

        // Au sol, ou posé sur un autre meuble
        float y = 0f;
        Transform s = support == null ? null : decor.Find(support);
        if (s != null)
        {
            Bounds bs = Limites(s);
            x += bs.center.x;
            z += bs.center.z;
            y = bs.max.y;
        }
        b = Limites(t);
        t.position += new Vector3(x - b.center.x, y - b.min.y, z - b.center.z);

        // Ramener le meuble à l'intérieur des murs
        b = Limites(t);
        t.position += new Vector3(Rentrer(b.min.x, b.max.x), 0, Rentrer(b.min.z, b.max.z));
    }

    static float Rentrer(float min, float max)
    {
        if (min < -Mur) return -Mur - min;
        if (max > Mur) return Mur - max;
        return 0f;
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