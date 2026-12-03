using UnityEngine;
using System.Collections.Generic;

public class Chessboard : MonoBehaviour
{
    public static Chessboard chessboard;
    public GameObject whiteQueenPrefab;
    public GameObject blackQueenPrefab;
    public Chesspiece[,] board = new Chesspiece[8,8];
    public List<GameObject> blackPieces;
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
    public bool CheckLegality(Chesspiece piece, (int, int) destinationSpace)
    {
        int column = piece.space.Item1;
        int row = piece.space.Item2;
        switch (piece.pieceType)
        {
            case "Pawn":
                if (piece.pieceColor == "White" && row - destinationSpace.Item2 <= 0)
                {
                    return false;
                }
                else if (piece.pieceColor == "Black" && row - destinationSpace.Item2 >= 0)
                {
                    return false;
                }
                if (Mathf.Abs(column - destinationSpace.Item1) == 1 && Mathf.Abs(row - destinationSpace.Item2) == 1)
                {
                    if (AllowPawnDiagonal(destinationSpace, piece.pieceColor))
                    {
                        return CheckOccupation(destinationSpace, piece.pieceColor, true);
                        Promotion(piece);
                        return CheckOccupation(destinationSpace.space, piece.pieceColor, true);
                    }
                    else
                    {
                        return false;
                    }
                }
                else if ((Mathf.Abs(column - destinationSpace.Item1) == 0 && Mathf.Abs(row - destinationSpace.Item2) == 1)
                    || (Mathf.Abs(column - destinationSpace.Item1) == 0 && Mathf.Abs(row - destinationSpace.Item2) == 2 && piece.firstMove)
                    && CheckBlocked(piece.space, destinationSpace))
                {
                    return CheckOccupation(destinationSpace, piece.pieceColor, false);
                }
                else
                {
                    return false;
                }
            case "Bishop":
                if (Mathf.Abs(column - destinationSpace.Item1) == Mathf.Abs(row - destinationSpace.Item2) 
                    && Mathf.Abs(column - destinationSpace.Item1) != 0
                    && CheckBlocked(piece.space, destinationSpace))
                {
                    return CheckOccupation(destinationSpace, piece.pieceColor, true);
                }
                else
                {
                    return false;
                }
            case "Knight":
                if (Mathf.Abs(column - destinationSpace.Item1) + Mathf.Abs(row - destinationSpace.Item2) == 3 
                    && (Mathf.Abs(column - destinationSpace.Item1) == 1 || Mathf.Abs(row - destinationSpace.Item2) == 1))
                {
                    return CheckOccupation(destinationSpace, piece.pieceColor, true);
                }
                else
                {
                    return false;
                }
            case "Rook":
                if ((Mathf.Abs(column - destinationSpace.Item1) > 0 && Mathf.Abs(row - destinationSpace.Item2) == 0) 
                    || (Mathf.Abs(column - destinationSpace.Item1) == 0 && Mathf.Abs(row - destinationSpace.Item2) > 0)
                    && CheckBlocked(piece.space, destinationSpace))
                {
                    return CheckOccupation(destinationSpace, piece.pieceColor, true);
                }
                else
                {
                    return false;
                }
            case "Queen":
                if ((Mathf.Abs(column - destinationSpace.Item1) == Mathf.Abs(row - destinationSpace.Item2)
                    && Mathf.Abs(column - destinationSpace.Item1) != 0) // Bishop logic
                    || (Mathf.Abs(column - destinationSpace.Item1) > 0 && Mathf.Abs(row - destinationSpace.Item2) == 0)
                    || (Mathf.Abs(column - destinationSpace.Item1) == 0 && Mathf.Abs(row - destinationSpace.Item2) > 0) // Rook logic
                    && CheckBlocked(piece.space, destinationSpace))
                {
                    return CheckOccupation(destinationSpace, piece.pieceColor, true);
                }
                else
                {
                    return false;
                }
            case "King":
                if ((Mathf.Abs(column - destinationSpace.Item1) == 1 && (Mathf.Abs(row - destinationSpace.Item2) < 2))
                    || (Mathf.Abs(column - destinationSpace.Item1) < 2 && (Mathf.Abs(row - destinationSpace.Item2) == 1)))
                {
                    return CheckOccupation(destinationSpace, piece.pieceColor, true);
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
        if (piece.pieceColor == "Black")
        {
            blackPieces.Remove(piece.gameObject);
        }
        Destroy(piece.gameObject);
    }

    bool CheckBlocked((int, int) piecePosition, (int,int) destination)
    {
        int columnMovement = piecePosition.Item1 - destination.Item1;
        int rowMovement = piecePosition.Item2 - destination.Item2;
        // No need to check the destination space since it will be checked by CheckOccupation()
        switch (columnMovement)
        {
            case < 0:
                columnMovement++;
                break;
            case 0:
                break;
            case > 0:
                columnMovement--;
                break;
        }
        switch (rowMovement)
        {
            case < 0:
                rowMovement++;
                break;
            case 0:
                break;
            case > 0:
                rowMovement--;
                break;
        }
        while (columnMovement != 0 || rowMovement != 0)
        {
            if (board[destination.Item1 + columnMovement, destination.Item2 + rowMovement] != null)
            {
                Debug.Log("Blocked");
                return false;
            }
            switch (columnMovement)
            {
                case < 0:
                    columnMovement++;
                    break;
                case 0:
                    break;
                case > 0: 
                    columnMovement--;
                    break;
            }
            switch (rowMovement)
            {
                case < 0:
                    rowMovement++;
                    break;
                case 0:
                    break;
                case > 0:
                    rowMovement--;
                    break;
            }
        }
        return true;
    }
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
