
using UnityEngine;
using System.Collections;

public class GestionEte : MonoBehaviour
{
    public int nombreRejetsNecessaires = 3;
    public float delaiTransition = 3f;

    public GestionSaisons gestionSaisons;

    private int rejetsRetires = 0;
    private bool eteTermine = false;

    public void EnregistrerRejet()
    {
        if (eteTermine)
            return;

        rejetsRetires++;

        Debug.Log("Rejets retirés : "
            + rejetsRetires + "/"
            + nombreRejetsNecessaires);

        if (rejetsRetires >= nombreRejetsNecessaires)
        {
            eteTermine = true;

            StartCoroutine(TransitionAutomne());
        }
    }

    private IEnumerator TransitionAutomne()
    {
        Debug.Log("Étape de l'été terminée !");

        yield return new WaitForSeconds(delaiTransition);

        if (gestionSaisons != null)
        {
            gestionSaisons.PasserAAutomne();
        }

        Debug.Log("Passage à l'automne !");
    }
}
