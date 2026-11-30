using UnityEngine;

public class Chessboard : MonoBehaviour
{
    public static Chessboard chessboard;
    Chesspiece[,] board = new Chesspiece[8,8];
    bool playersTurn = true;
    public bool canCheat;
    private void Awake()
    {
        if (chessboard == null)
        {
            chessboard = this;
        }
        else
        {
            Destroy(this);
        }
    }

    public bool CheckLegality(Chesspiece piece, BoardSpace destinationSpace)
    {
        switch (piece.pieceType)
        {
            case "pawn":
                if (CheckOccupation(destinationSpace.space, piece.pieceColor))
                {
                    return true;
                }
                else
                {
                    return false;
                }
                break;
            case "bishop":
                return true;
                break;
            case "knight":
                return true;
                break;
            case "rook":
                return true;
                break;
            case "queen":
                return true;
                break;
            case "king":
                return true;
                break;
            default:
                return true;
        }
    }

    public bool CheckOccupation((int, int) space, string color) 
    {
        if (board[space.Item1, space.Item2] != null)
        {
            if (color == board[space.Item1, space.Item2].pieceColor)
            {
                return false;
            }
            else
            {
                KillPiece(board[space.Item1, space.Item2]);
                return true;
            }
        }
        else
        {
            return true;
        }
    }
    public bool AllowPawnDiagonal((int,int) space, string color)
    {
        if (board[space.Item1, space.Item2] != null)
        {
            if (color != board[space.Item1, space.Item2].pieceColor)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
    }

    public void KillPiece(Chesspiece piece)
    {
        board[piece.space.Item1, piece.space.Item2] = null;
        Destroy(piece.gameObject);
    }
}
