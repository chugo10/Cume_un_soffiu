using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Collections.Generic;
using System.Collections;

public class DetectionDepotPierre : MonoBehaviour
{
    public GameObject confirmationPierre;
    public int nombrePierresNecessaires = 3;

    public GameObject elementsPrintemps;
    public float delaiTransition = 3f;

    public GestionSaisons gestionSaisons;

    private bool hiverTermine = false;

    private HashSet<XRGrabInteractable> pierresDeposees =
        new HashSet<XRGrabInteractable>();

    private void Start()
    {
        if (confirmationPierre != null)
            confirmationPierre.SetActive(false);

        if (elementsPrintemps != null)
            elementsPrintemps.SetActive(false);
    }

    private void OnTriggerStay(Collider other)
    {
        if (hiverTermine)
            return;

        XRGrabInteractable grab =
            other.GetComponentInParent<XRGrabInteractable>();

        if (grab == null || grab.isSelected)
            return;

        if (!grab.CompareTag("Pierre"))
            return;

        Rigidbody rb = grab.GetComponent<Rigidbody>();

        if (rb == null || rb.isKinematic)
            return;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        if (pierresDeposees.Add(grab))
        {
            Debug.Log("Pierres déposées : " +
                pierresDeposees.Count + "/" +
                nombrePierresNecessaires);
        }

        if (pierresDeposees.Count >= nombrePierresNecessaires)
        {
            hiverTermine = true;

            if (confirmationPierre != null)
                confirmationPierre.SetActive(true);

            Debug.Log("Étape de l'hiver terminée !");

            StartCoroutine(TransitionPrintemps());
        }
    }

    private IEnumerator TransitionPrintemps()
    {
        yield return new WaitForSeconds(delaiTransition);

        if (confirmationPierre != null)
            confirmationPierre.SetActive(false);

        if (gestionSaisons != null)
            gestionSaisons.PasserAuPrintemps();

        if (elementsPrintemps != null)
            elementsPrintemps.SetActive(true);

        Debug.Log("Le printemps commence !");
    }
}