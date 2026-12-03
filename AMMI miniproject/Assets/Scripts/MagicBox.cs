using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
public class MagicBox : MonoBehaviour
{
    public bool boxIsOpen; // Make this active with voice threshold
    public XRInteractionManager xrManager;
    public GameObject[] whitePiecePrefabs;
    public void PutPieceInHand(SelectEnterEventArgs args)
    {
        if (boxIsOpen/* && Head is under the table*/)
        {
            GameObject randomPiece = Instantiate(whitePiecePrefabs[Random.Range(0, whitePiecePrefabs.Length - 1)]);
            
            xrManager.SelectEnter(args.interactorObject, randomPiece.GetComponent<XRGrabInteractable>());
        }
    }
}
}
