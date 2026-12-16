
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Collections;

public class DetectionGreffe : MonoBehaviour
{
    public GameObject passeur;

    private bool greffeTerminee = false;

    private void OnTriggerStay(Collider other)
    {
        if (greffeTerminee)
            return;

        XRGrabInteractable greffon =
            other.GetComponentInParent<XRGrabInteractable>();

        if (greffon == null || greffon.isSelected)
            return;

        Rigidbody rb = greffon.GetComponent<Rigidbody>();

        if (rb == null || rb.isKinematic)
            return;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.useGravity = false;
        rb.isKinematic = true;

        greffeTerminee = true;

        if (passeur != null)
        {
            passeur.SetActive(true);

            AudioSource voix = passeur.GetComponent<AudioSource>();

            if (voix != null && voix.clip != null)
            {
                voix.Play();
                StartCoroutine(AttendreFinVoix(voix));
            }
        }

        Debug.Log("Greffe terminée !");
    }

    private IEnumerator AttendreFinVoix(AudioSource voix)
    {
        yield return new WaitWhile(() => voix.isPlaying);

        DisparitionPasseur disparition =
            passeur.GetComponent<DisparitionPasseur>();

        if (disparition != null)
        {
            disparition.FaireDisparaitre();
        }
    }
}
