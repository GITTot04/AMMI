using UnityEngine;

public class Chessboard : MonoBehaviour
{
    public static Chessboard chessboard;
    Chesspiece[,] board = new Chesspiece[8, 8];
    public GameObject whiteQueenPrefab;
    public GameObject blackQueenPrefab;
    bool playersTurn = true;
    bool canCheat;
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
        int column = piece.space.Item1;
        int row = piece.space.Item2;
        switch (piece.pieceType)
        {
            case "pawn":
                if (piece.pieceColor == "White" && column - destinationSpace.space.Item1 <= 0)
                {
                    return false;
                }
                else if (piece.pieceColor == "Black" && column - destinationSpace.space.Item1 >= 0)
                {
                    return false;
                }
                if (Mathf.Abs(column - destinationSpace.space.Item1) == 1 && Mathf.Abs(row - destinationSpace.space.Item2) == 1)
                {
                    if (AllowPawnDiagonal(destinationSpace.space, piece.pieceColor))
                    {
                        return CheckOccupation(destinationSpace.space, piece.pieceColor, true);
                    }
                    else
                    {
                        return false;
                    }
                }
                else if ((Mathf.Abs(column - destinationSpace.space.Item1) == 1 && Mathf.Abs(row - destinationSpace.space.Item2) == 0) || (Mathf.Abs(column - destinationSpace.space.Item1) == 2 && Mathf.Abs(row - destinationSpace.space.Item2) == 0 && piece.firstMove))
                {
                    return CheckOccupation(destinationSpace.space, piece.pieceColor, false);
                }
                else
                {
                    return false;
                }
            case "bishop":
                if (Mathf.Abs(column - destinationSpace.space.Item1) == Mathf.Abs(row - destinationSpace.space.Item2) && Mathf.Abs(column - destinationSpace.space.Item1) != 0)
                {
                    return CheckOccupation(destinationSpace.space, piece.pieceColor, true);
                }
                else
                {
                    return false;
                }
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

    public bool CheckOccupation((int, int) space, string color, bool canKill)
    {
        if (board[space.Item1, space.Item2] != null)
        {
            if (color == board[space.Item1, space.Item2].pieceColor)
            {
                return false;
            }
            else
            {
                if (canKill) // Special check for pawns since they can not kill by moving directly forward
                {
                    KillPiece(board[space.Item1, space.Item2]);
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        else
        {
            return true;
        }
    }
    public bool AllowPawnDiagonal((int, int) space, string color)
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

    void Promotion(Chesspiece piece)
    {
        if (piece.pieceColor == "White" && piece.space.Item2 == 0)
        {
            piece.gameObject.SetActive(false);

            GameObject promotedPawn = Instantiate(whiteQueenPrefab, piece.transform.position, piece.transform.rotation);
            promotedPawn.GetComponent<Chesspiece>().space = piece.space;

            Destroy(piece.gameObject);
        }
        else if (piece.pieceColor == "Black" && piece.space.Item2 == 7)
        {

        }
    }
}
// HI