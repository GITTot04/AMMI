using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PiecePlacer : MonoBehaviour
{
    public Chesspiece heldPiece;
    public LayerMask boardMask;

    public void GrabPiece(SelectEnterEventArgs args)
    {
        heldPiece = args.interactableObject.transform.GetComponent<Chesspiece>();
        Debug.Log($"Holding {heldPiece.name}");
    }

    public void PlacePiece()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, Mathf.Infinity, boardMask))
        {
            Debug.Log($"Trying to place on {hit.transform.gameObject.name}");
            heldPiece.MovePiece(hit.transform.GetComponent<BoardSpace>());
            // Lose your turn here or if the move is allowed
        }
        else
        {
            Debug.Log($"Returning to {heldPiece.currentPosition}");
            heldPiece.transform.position = heldPiece.currentPosition;
            // Maybe rotation too
        }
    }
}
