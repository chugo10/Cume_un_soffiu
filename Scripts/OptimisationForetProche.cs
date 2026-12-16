
using UnityEngine;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class OptimisationForetProche : MonoBehaviour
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
            Debug.LogWarning("Choisir un arbre different de la reference !");
            return;
        }

        Optimiser(arbreTest);
    }

    [ContextMenu("Optimiser toute la foret proche")]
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

        Dictionary<string, MeshFilter> references =
            new Dictionary<string, MeshFilter>();

        MeshFilter[] filtresReference =
            arbreOptimiseReference
            .GetComponentsInChildren<MeshFilter>(true);

        foreach (MeshFilter filtre in filtresReference)
        {
            if (filtre.sharedMesh != null)
                references[filtre.gameObject.name] = filtre;
        }

        MeshFilter[] filtresCibles =
            cible.GetComponentsInChildren<MeshFilter>(true);

        Undo.IncrementCurrentGroup();
        int groupeUndo = Undo.GetCurrentGroup();

        Undo.SetCurrentGroupName("Optimisation foret proche");

        int nombreModifications = 0;

        foreach (MeshFilter filtre in filtresCibles)
        {
            string nom = filtre.gameObject.name;

            if (nom != "EU43Leaf1" &&
                nom != "EU43Leaf2" &&
                nom != "EU43Bark4" &&
                nom != "EU43Trunk4" &&
                nom != "EU43Twig1")
                continue;

            if (!references.TryGetValue(
                nom, out MeshFilter reference))
                continue;

            if (filtre == reference)
                continue;

            Undo.RecordObject(filtre, "Remplacer mesh");

            filtre.sharedMesh = reference.sharedMesh;

            PrefabUtility.RecordPrefabInstancePropertyModifications(
                filtre);

            EditorUtility.SetDirty(filtre);

            MeshRenderer renduCible =
                filtre.GetComponent<MeshRenderer>();

            MeshRenderer renduReference =
                reference.GetComponent<MeshRenderer>();

            if (renduCible != null &&
                renduReference != null)
            {
                Undo.RecordObject(
                    renduCible, "Appliquer LOD");

                SerializedObject source =
                    new SerializedObject(renduReference);

                SerializedObject destination =
                    new SerializedObject(renduCible);

                SerializedProperty propriete =
                    source.GetIterator();

                bool entrerEnfants = true;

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
                        }
                    }
                }

                destination.ApplyModifiedProperties();

                PrefabUtility
                    .RecordPrefabInstancePropertyModifications(
                        renduCible);

                EditorUtility.SetDirty(renduCible);
            }

            nombreModifications++;
        }

        Undo.CollapseUndoOperations(groupeUndo);

        Debug.Log(
            nombreModifications +
            " meshes optimises dans " + cible.name);
    }

#endif
}
