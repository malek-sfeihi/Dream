using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MalekSurLit
{
    [MenuItem("Reverie/Malek sur le lit (Chambre)")]
    static void Placer()
    {
        GameObject lit = GameObject.Find("bedSingle");
        GameObject joueur = GameObject.Find("PlayerCapsule");
        if (lit == null || joueur == null)
        {
            Debug.LogError("Ouvre la scène Chambre : bedSingle ou PlayerCapsule introuvable.");
            return;
        }

        Transform tete = null;
        foreach (Transform t in joueur.GetComponentsInChildren<Transform>(true))
            if (t.name == "PlayerCameraRoot") tete = t;
        if (tete == null)
        {
            Debug.LogError("PlayerCameraRoot introuvable dans PlayerCapsule.");
            return;
        }

        // Milieu du lit, et hauteur du matelas à cet endroit
        Bounds b = lit.GetComponent<Renderer>().bounds;
        float hauteur = b.min.y + b.size.y * 0.6f;
        Physics.SyncTransforms();
        Vector3 depart = new Vector3(b.center.x, b.max.y + 0.5f, b.center.z);
        foreach (RaycastHit touche in Physics.RaycastAll(depart, Vector3.down, 5f))
            if (touche.collider.gameObject == lit) hauteur = touche.point.y;

        Undo.RecordObject(joueur.transform, "Malek sur le lit");
        joueur.transform.position = new Vector3(b.center.x, hauteur + 0.05f, b.center.z);
        joueur.transform.rotation = Quaternion.Euler(0f, 60f, 0f);

        ReveilMalek reveil = joueur.GetComponent<ReveilMalek>();
        if (reveil == null) reveil = Undo.AddComponent<ReveilMalek>(joueur);
        reveil.tete = tete;
        EditorUtility.SetDirty(reveil);

        EditorSceneManager.MarkSceneDirty(joueur.scene);
        Debug.Log("Malek est sur le lit : " + joueur.transform.position);
    }
}