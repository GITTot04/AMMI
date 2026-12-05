using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    BoardSpace[] spaces;
    Animator anim;
    private void Start()
    {
        spaces = FindObjectsByType<BoardSpace>(FindObjectsSortMode.None);
        anim = GetComponent<Animator>();
    }
    public IEnumerator MovePieceAfterDelay()
    {
        Chessboard.chessboard.playersTurn = false;
        anim.SetBool("IsWitchTurn", true);
        yield return new WaitForSeconds(2f);
        bool hasMoved = false;
        while (!hasMoved)
        {
            Chesspiece randomPiece = Chessboard.chessboard.blackPieces[Random.Range(0, Chessboard.chessboard.blackPieces.Count - 1)].GetComponent<Chesspiece>();
            BoardSpace randomSpace = spaces[Random.Range(0, 63)];
            Debug.Log($"Tried moving {randomPiece}");
            if (Chessboard.chessboard.CheckLegality(randomPiece, randomSpace.space))
            {
                Debug.Log($"Moved {randomPiece}");
                Chessboard.chessboard.board[randomPiece.space.Item1, randomPiece.space.Item2] = null;
                randomPiece.space = randomSpace.space;
                Chessboard.chessboard.board[randomPiece.space.Item1, randomPiece.space.Item2] = randomPiece;
                randomPiece.transform.rotation = randomPiece.standardRotation;
                randomPiece.transform.position = randomSpace.transform.position + new Vector3(0, randomPiece.offsetY, 0);
                randomPiece.currentPosition = transform.position;
                randomPiece.firstMove = false;
                hasMoved = true;
                anim.SetBool("IsWitchTurn", false);
                Chessboard.chessboard.playersTurn = true;
            }
        }
    }

}
