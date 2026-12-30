using TMPro;
using UnityEngine;

public class CadreTexte : MonoBehaviour
{
    public TMP_Text texte;
    public CanvasGroup groupe;

    // Le cadre suit la transparence du texte
    void LateUpdate()
    {
        groupe.alpha = string.IsNullOrEmpty(texte.text) ? 0f : texte.alpha;
    }
}