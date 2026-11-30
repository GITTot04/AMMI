using UnityEngine;

public class Chesspiece : MonoBehaviour
{
    public string pieceType;
    public string pieceColor;
    public (int, int) space;
    public bool firstMove = true;
    public  void MovePiece()
    {
        /*
        if ( Chessboard.chessboard.CheckLegality(this, INSERT DESTINATION SPACE HERE) )
        {
            // Move the piece
            firstMove = false;
        }
        */
    }
}
