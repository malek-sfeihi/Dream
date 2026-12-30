using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class OmbreMalek
{
    const float Taille = 1.5f;   // taille de Malek en mètres

    [MenuItem("Reverie/Ombre de Malek (Chambre ou Jardin)")]
    static void Creer()
    {
        GameObject malek = Selection.activeGameObject;
        GameObject joueur = GameObject.Find("PlayerCapsule");
        if (malek == null || joueur == null || malek.scene != joueur.scene
            || malek.transform.IsChildOf(joueur.transform)
            || joueur.transform.IsChildOf(malek.transform)
            || malek.GetComponentsInChildren<MeshFilter>(true).Length == 0)
        {
            Debug.LogError("Colle Malek dans la scène et garde-la sélectionnée.");
            return;
        }

        Transform ancienne = joueur.transform.Find("OmbreMalek");
        if (ancienne != null) Object.DestroyImmediate(ancienne.gameObject);

        // La capsule n'a plus d'ombre
        foreach (Renderer r in joueur.GetComponentsInChildren<Renderer>(true))
            r.shadowCastingMode = ShadowCastingMode.Off;

        malek.name = "OmbreMalek";
        malek.SetActive(true);
        malek.transform.SetParent(joueur.transform, true);

        // Invisible : seulement l'ombre, sans collision ni lumière
        foreach (Renderer r in malek.GetComponentsInChildren<Renderer>(true))
            r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        foreach (Collider c in malek.GetComponentsInChildren<Collider>(true)) c.enabled = false;
        foreach (Light l in malek.GetComponentsInChildren<Light>(true)) l.enabled = false;
        foreach (Flotter f in malek.GetComponentsInChildren<Flotter>(true)) f.enabled = false;

        // Bonne taille, pieds au sol, dans la direction du joueur
        malek.transform.rotation = Quaternion.identity;
        malek.transform.localScale *= Taille / Limites(malek).size.y;
        malek.transform.rotation = joueur.transform.rotation;

        Bounds b = Limites(malek);
        Vector3 pieds = joueur.transform.position;
        malek.transform.position += new Vector3(
            pieds.x - b.center.x, pieds.y - b.min.y, pieds.z - b.center.z);

        EditorSceneManager.MarkSceneDirty(joueur.scene);
        Debug.Log("Ombre de Malek prête !");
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