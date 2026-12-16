using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Collections.Generic;
using System.Collections;

public class DetectionRecolte : MonoBehaviour
{
    public int nombreChataignesNecessaires = 5;
    public float delaiFin = 3f;

    public GameObject passeurFinal;

    private bool recolteTerminee = false;

    private HashSet<XRGrabInteractable> chataignesRecoltees =
        new HashSet<XRGrabInteractable>();

    private void OnTriggerStay(Collider other)
    {
        if (recolteTerminee)
            return;

        XRGrabInteractable chataigne =
            other.GetComponentInParent<XRGrabInteractable>();

        if (chataigne == null || chataigne.isSelected)
            return;

        if (!chataigne.CompareTag("Chataigne"))
            return;

        Rigidbody rb = chataigne.GetComponent<Rigidbody>();

        if (rb == null || rb.isKinematic)
            return;

        if (chataignesRecoltees.Add(chataigne))
        {
            chataigne.enabled = false;

            rb.isKinematic = false;
            rb.useGravity = true;

            Debug.Log("Châtaignes récoltées : "
                + chataignesRecoltees.Count + "/"
                + nombreChataignesNecessaires);
        }

        if (chataignesRecoltees.Count >=
            nombreChataignesNecessaires)
        {
            recolteTerminee = true;

            StartCoroutine(FinRecolte());
        }
    }

    private IEnumerator FinRecolte()
    {
        Debug.Log("Récolte terminée !");

        yield return new WaitForSeconds(delaiFin);

        Debug.Log("Cycle des quatre saisons terminé !");

        if (passeurFinal != null)
        {
            passeurFinal.SetActive(true);

            Debug.Log("Conclusion narrative déclenchée !");
        }
        else
        {
            Debug.LogWarning("Passeur final non attribué !");
        }
    }
}
