using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit;
public class MagicBox : MonoBehaviour
{
    public bool boxIsOpen;
    public XRInteractionManager xrManager;
    public GameObject[] whitePiecePrefabs;
    public Animation anim;
    public void PutPieceInHand(SelectExitEventArgs args)
    {
        Debug.Log("Check if box is open");
        if (boxIsOpen)
        {
            Debug.Log("Box was open");
            GameObject randomPiece = Instantiate(whitePiecePrefabs[Random.Range(0, whitePiecePrefabs.Length - 1)]);
            args.manager.SelectEnter(args.interactorObject, randomPiece.GetComponent<XRGrabInteractable>());
            args.interactorObject.transform.GetComponent<PiecePlacer>().heldPiece = randomPiece.GetComponent<Chesspiece>();
        }
    }

    public void OpenBox()
    {
        boxIsOpen = true;
        anim.Play("CubeAnimationDown");
    }
    public void CloseBox()
    {
        boxIsOpen = false;
        anim.Play("CubeAnimationUp");
    }
}
