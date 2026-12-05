using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PiecePlacer : MonoBehaviour
{
    public Chesspiece heldPiece;
    public LayerMask boardMask;

    public void GrabPiece(SelectEnterEventArgs args)
    {
        if (args.interactableObject.transform.GetComponent<Chesspiece>() != null)
        {
            heldPiece = args.interactableObject.transform.GetComponent<Chesspiece>();
            Debug.Log($"Holding {heldPiece.name}");
        }
    }

    public void PlacePiece()
    {
        if (heldPiece != null)
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.forward, out hit, Mathf.Infinity, boardMask))
            {
                BoardSpace hitSpace = hit.transform.GetComponent<BoardSpace>();
                Debug.Log($"Trying to place on {hit.transform.gameObject.name}");
                heldPiece.MovePiece(hitSpace);
                // Lose your turn here or if the move is allowed
            }
            else
            {
                if (heldPiece.currentPosition != Vector3.zero)
                {
                    Debug.Log($"Returning to {heldPiece.currentPosition}");
                    heldPiece.transform.position = heldPiece.currentPosition;
                    heldPiece.transform.rotation = heldPiece.standardRotation;
                }
                else
                {
                    Destroy(heldPiece.gameObject);
                }
            }
        }
    }
}
