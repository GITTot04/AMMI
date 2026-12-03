using UnityEngine;

public class Chessboard : MonoBehaviour
{
    public static Chessboard chessboard;
    public GameObject whiteQueenPrefab;
    public GameObject blackQueenPrefab;
    public Chesspiece[,] board = new Chesspiece[8,8];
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
        int column = piece.space.Item1;
        int row = piece.space.Item2;
        switch (piece.pieceType)
        {
            case "Pawn":
                if (piece.pieceColor == "White" && row - destinationSpace.space.Item2 <= 0)
                {
                    return false;
                }
                else if (piece.pieceColor == "Black" && row - destinationSpace.space.Item2 >= 0)
                {
                    return false;
                }
                if (Mathf.Abs(column - destinationSpace.space.Item1) == 1 && Mathf.Abs(row - destinationSpace.space.Item2) == 1)
                {
                    if (AllowPawnDiagonal(destinationSpace.space, piece.pieceColor))
                    {
                        Promotion(piece);
                        return CheckOccupation(destinationSpace.space, piece.pieceColor, true);
                    }
                    else
                    {
                        return false;
                    }
                }
                else if ((Mathf.Abs(column - destinationSpace.space.Item1) == 0 && Mathf.Abs(row - destinationSpace.space.Item2) == 1) 
                    || (Mathf.Abs(column - destinationSpace.space.Item1) == 0 && Mathf.Abs(row - destinationSpace.space.Item2) == 2 && piece.firstMove))
                {
                    return CheckOccupation(destinationSpace.space, piece.pieceColor, false);
                }
                else
                {
                    return false;
                }
            case "Bishop":
                if (Mathf.Abs(column - destinationSpace.space.Item1) == Mathf.Abs(row - destinationSpace.space.Item2) 
                    && Mathf.Abs(column - destinationSpace.space.Item1) != 0)
                {
                    return CheckOccupation(destinationSpace.space, piece.pieceColor, true);
                }
                else
                {
                    return false;
                }
            case "Knight":
                if (Mathf.Abs(column - destinationSpace.space.Item1) + Mathf.Abs(row - destinationSpace.space.Item2) == 3 
                    && (Mathf.Abs(column - destinationSpace.space.Item1) == 1 || Mathf.Abs(row - destinationSpace.space.Item2) == 1))
                {
                    return CheckOccupation(destinationSpace.space, piece.pieceColor, true);
                }
                else
                {
                    return false;
                }
            case "Rook":
                if ((Mathf.Abs(column - destinationSpace.space.Item1) > 0 && Mathf.Abs(row - destinationSpace.space.Item2) == 0) 
                    || (Mathf.Abs(column - destinationSpace.space.Item1) == 0 && Mathf.Abs(row - destinationSpace.space.Item2) > 0))
                {
                    return CheckOccupation(destinationSpace.space, piece.pieceColor, true);
                }
                else
                {
                    return false;
                }
            case "Queen":
                if ((Mathf.Abs(column - destinationSpace.space.Item1) == Mathf.Abs(row - destinationSpace.space.Item2)
                    && Mathf.Abs(column - destinationSpace.space.Item1) != 0) // Bishop logic
                    || (Mathf.Abs(column - destinationSpace.space.Item1) > 0 && Mathf.Abs(row - destinationSpace.space.Item2) == 0)
                    || (Mathf.Abs(column - destinationSpace.space.Item1) == 0 && Mathf.Abs(row - destinationSpace.space.Item2) > 0) // Rook logic
                    )
                {
                    return CheckOccupation(destinationSpace.space, piece.pieceColor, true);
                }
                else
                {
                    return false;
                }
            case "King":
                if ((Mathf.Abs(column - destinationSpace.space.Item1) == 1 && (Mathf.Abs(row - destinationSpace.space.Item2) < 2))
                    || (Mathf.Abs(column - destinationSpace.space.Item1) < 2 && (Mathf.Abs(row - destinationSpace.space.Item2) == 1)))
                {
                    return CheckOccupation(destinationSpace.space, piece.pieceColor, true);
                }
                else
                {
                    return false;
                }
            default:
                Debug.Log("Forgot to give the piece a name");
                return false;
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
            piece.gameObject.SetActive(false);

            GameObject promotedPawn = Instantiate(blackQueenPrefab, piece.transform.position, piece.transform.rotation);
            promotedPawn.GetComponent<Chesspiece>().space = piece.space;

            Destroy(piece.gameObject);
        }
    }
}
