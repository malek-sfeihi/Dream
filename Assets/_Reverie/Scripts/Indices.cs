using UnityEngine;
using TMPro;

public class Indices : MonoBehaviour
{
    public TMP_Text texte;
    public GameObject mondeReve;
    public Transform joueur;
    public float zEnigme = -100f;   // l'énigme commence à partir de ce Z

    [TextArea] public string indiceTrajet;
    [TextArea] public string indiceReel;
    [TextArea] public string indiceReve;

    void Update()
    {
        if (joueur.position.z < zEnigme) texte.text = indiceTrajet;
        else texte.text = mondeReve.activeSelf ? indiceReve : indiceReel;
    }
}