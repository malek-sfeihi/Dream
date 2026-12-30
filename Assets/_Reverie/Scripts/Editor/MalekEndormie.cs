using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MalekEndormie
{
    const float Taille = 1.5f;   // longueur de Malek sur le lit

    [MenuItem("Reverie/Coucher Malek (Chambre)")]
    static void Coucher()
    {
        GameObject malek = Selection.activeGameObject;
        GameObject lit = GameObject.Find("bedSingle");
        if (malek == null || lit == null || malek.scene != lit.scene || malek == lit)
        {
            Debug.LogError("Ouvre la Chambre et sélectionne Malek dans la Hierarchy.");
            return;
        }
        if (malek.GetComponentsInChildren<MeshFilter>(true).Length == 0)
        {
            Debug.LogError("L'objet sélectionné n'a pas de modèle : sélectionne Malek.");
            return;
        }

        Transform reve = null;
        foreach (GameObject racine in malek.scene.GetRootGameObjects())
            foreach (Transform t in racine.GetComponentsInChildren<Transform>(true))
                if (t.name == "MondeReve") reve = t;
        if (reve == null || reve.IsChildOf(malek.transform))
        {
            Debug.LogError("MondeReve introuvable, ou mauvais objet sélectionné.");
            return;
        }

        malek.name = "MalekEndormie";
        malek.transform.SetParent(reve, true);

        // Elle ne bouge pas et ne bloque pas le joueur
        foreach (Flotter f in malek.GetComponentsInChildren<Flotter>(true)) f.enabled = false;
        foreach (Collider c in malek.GetComponentsInChildren<Collider>(true)) c.enabled = false;

        // Bonne taille, puis couchée sur le dos, tête vers l'oreiller
        malek.transform.rotation = Quaternion.identity;
        malek.transform.localScale *= Taille / Limites(malek).size.y;
        malek.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);

        // Hauteur du matelas
        Bounds b = lit.GetComponent<Renderer>().bounds;
        float hauteur = b.min.y + b.size.y * 0.6f;
        Physics.SyncTransforms();
        Vector3 depart = new Vector3(b.center.x, b.max.y + 0.5f, b.center.z);
        foreach (RaycastHit touche in Physics.RaycastAll(depart, Vector3.down, 5f))
            if (touche.collider.gameObject == lit) hauteur = touche.point.y;

        Bounds m = Limites(malek);
        malek.transform.position += new Vector3(
            b.center.x - m.center.x, hauteur - m.min.y, b.center.z - m.center.z);

        EditorSceneManager.MarkSceneDirty(malek.scene);
        Debug.Log("Malek dort sur le lit !");
    }

    static Bounds Limites(GameObject objet)
    {
        Bounds total = new Bounds();
        bool premier = true;
        foreach (MeshFilter f in objet.GetComponentsInChildren<MeshFilter>(true))
        {
            if (f.sharedMesh == null) continue;
            Bounds b = f.sharedMesh.bounds;
            for (int i = 0; i < 8; i++)
            {
                Vector3 coin = b.center + Vector3.Scale(b.extents, new Vector3(
                    (i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                Vector3 p = f.transform.TransformPoint(coin);
                if (premier) { total = new Bounds(p, Vector3.zero); premier = false; }
                else total.Encapsulate(p);
            }
        }
        return total;
    }
}