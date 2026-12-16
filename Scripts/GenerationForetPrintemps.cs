using UnityEngine;

public class GenerationForetPrintemps : MonoBehaviour
{
    public Transform chataigniersHiver;
    public Transform chataigniersPrintemps;
    public GameObject modelePrintemps;

    public float multiplicateurEchelle = 2f;
    public float decalageHauteur = 0.09f;

    [ContextMenu("Generer la foret du printemps")]
    public void GenererForet()
    {
        if (chataigniersHiver == null ||
            chataigniersPrintemps == null ||
            modelePrintemps == null)
        {
            Debug.LogWarning("References manquantes !");
            return;
        }

        foreach (Transform arbre in chataigniersHiver)
        {
            GameObject nouvelArbre = Instantiate(
                modelePrintemps,
                arbre.position,
                arbre.rotation,
                chataigniersPrintemps
            );

            nouvelArbre.name = arbre.name + "_Printemps";

            nouvelArbre.transform.localScale =
                arbre.localScale * multiplicateurEchelle;

            nouvelArbre.transform.position +=
                Vector3.up * decalageHauteur;

            nouvelArbre.SetActive(true);
        }

        Debug.Log("Foret du printemps generee !");
    }
}