using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class OptimisationForetPrintemps : MonoBehaviour
{
    [Header("References")]
    public GameObject arbreOptimiseReference;
    public GameObject chataigniersPrintemps;
    public GameObject arbreTest;

#if UNITY_EDITOR

    [ContextMenu("Optimiser uniquement l'arbre test")]
    public void OptimiserArbreTest()
    {
        if (arbreOptimiseReference == null ||
            arbreTest == null)
        {
            Debug.LogWarning("References manquantes !");
            return;
        }

        if (arbreTest == arbreOptimiseReference)
        {
            Debug.LogWarning(
                "Choisir un arbre different de la reference !");
            return;
        }

        Optimiser(arbreTest);
    }

    [ContextMenu("Optimiser toute la foret printemps")]
    public void OptimiserTouteLaForet()
    {
        if (arbreOptimiseReference == null ||
            chataigniersPrintemps == null)
        {
            Debug.LogWarning("References manquantes !");
            return;
        }

        Optimiser(chataigniersPrintemps);
    }

    private void Optimiser(GameObject cible)
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Quitter le mode Play !");
            return;
        }

        Dictionary<string, MeshRenderer> references =
            new Dictionary<string, MeshRenderer>();

        MeshRenderer[] rendusReference =
            arbreOptimiseReference
            .GetComponentsInChildren<MeshRenderer>(true);

        foreach (MeshRenderer rendu in rendusReference)
        {
            references[rendu.gameObject.name] = rendu;
        }

        MeshRenderer[] rendusCibles =
            cible.GetComponentsInChildren<MeshRenderer>(true);

        Undo.IncrementCurrentGroup();
        int groupeUndo = Undo.GetCurrentGroup();

        Undo.SetCurrentGroupName(
            "Optimisation foret printemps");

        int nombreModifications = 0;

        foreach (MeshRenderer renduCible in rendusCibles)
        {
            string nom = renduCible.gameObject.name;

            if (nom != "EU43Bark4" &&
                nom != "EU43Leaf1" &&
                nom != "EU43Leaf2" &&
                nom != "EU43Trunk4" &&
                nom != "EU43Twig1")
                continue;

            if (!references.TryGetValue(
                nom, out MeshRenderer renduReference))
                continue;

            if (renduCible == renduReference)
                continue;

            Undo.RecordObject(
                renduCible, "Appliquer LOD");

            SerializedObject source =
                new SerializedObject(renduReference);

            SerializedObject destination =
                new SerializedObject(renduCible);

            SerializedProperty propriete =
                source.GetIterator();

            bool entrerEnfants = true;
            bool modification = false;

            while (propriete.NextVisible(entrerEnfants))
            {
                entrerEnfants = false;

                if (propriete.name.ToLowerInvariant()
                    .Contains("lod"))
                {
                    if (destination.FindProperty(
                        propriete.propertyPath) != null)
                    {
                        destination.CopyFromSerializedProperty(
                            propriete);

                        modification = true;
                    }
                }
            }

            if (modification)
            {
                destination.ApplyModifiedProperties();

                PrefabUtility
                    .RecordPrefabInstancePropertyModifications(
                        renduCible);

                EditorUtility.SetDirty(renduCible);

                nombreModifications++;
            }
        }

        Undo.CollapseUndoOperations(groupeUndo);

        Debug.Log(
            nombreModifications +
            " meshes optimises dans " + cible.name);
    }

#endif
}