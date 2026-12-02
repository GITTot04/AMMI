using UnityEngine;

public class Chesspiece : MonoBehaviour
{
    public string pieceType;
    public string pieceColor;
    public (int, int) space;
    public bool firstMove = true;
    public Vector3 currentPosition;

    private void Start()
    {
        currentPosition = transform.position;
    }
    public void MovePiece(BoardSpace boardSpace)
    {
        if (Chessboard.chessboard.CheckLegality(this, boardSpace))
        {
            Debug.Log("MOVED");
            // Move the piece
            firstMove = false;
        }
    }
}
