using UnityEngine;
using System.Collections;

public class Chesspiece : MonoBehaviour
{
    public string pieceType;
    public string pieceColor;
    public (int, int) space;
    public bool firstMove = true;
    public Vector3 currentPosition;
    public Quaternion standardRotation;
    public LayerMask boardMask;
    public float offsetY;
    Enemy enemy;
    MagicBox magicBox;
    public bool originalPiece;

    private void Start()
    {
        enemy = GameObject.Find("Enemy").GetComponent<Enemy>();
        magicBox = GameObject.FindGameObjectWithTag("Empty").GetComponent<MagicBox>();
        if (originalPiece)
        {
            currentPosition = transform.position;
            standardRotation = transform.rotation;
            StartCoroutine(CheckBelow());
        }
        offsetY = transform.lossyScale.y * 0.5f;
    }

    public void MovePiece(BoardSpace boardSpace)
    {
        if (Chessboard.chessboard.playersTurn)
        {
            if (originalPiece)
            {
                if (Chessboard.chessboard.CheckLegality(this, boardSpace.space))
                {
                    Debug.Log("MOVED");
                    Chessboard.chessboard.board[space.Item1, space.Item2] = null;
                    space = boardSpace.space;
                    Chessboard.chessboard.board[space.Item1, space.Item2] = this;
                    transform.rotation = standardRotation;
                    transform.position = boardSpace.transform.position + new Vector3(0, offsetY, 0);
                    currentPosition = transform.position;
                    firstMove = false;
                    StartCoroutine(enemy.MovePieceAfterDelay());
                }
                else
                {
                    Debug.Log("Illegal Move!!");
                    transform.rotation = standardRotation;
                    transform.position = currentPosition;
                    // Check if you are allowed to cheat
                }
            }
            else
            {
                if (Chessboard.chessboard.board[boardSpace.space.Item1, boardSpace.space.Item2] == null)
                {
                    Chessboard.chessboard.board[space.Item1, space.Item2] = null;
                    space = boardSpace.space;
                    Chessboard.chessboard.board[space.Item1, space.Item2] = this;
                    standardRotation.eulerAngles = new Vector3(0, 0, 0);
                    transform.rotation = standardRotation;
                    transform.position = boardSpace.transform.position + new Vector3(0, offsetY, 0);
                    currentPosition = transform.position;
                    firstMove = false;
                    originalPiece = true;
                    magicBox.CloseBox();
                    StartCoroutine(enemy.MovePieceAfterDelay());
                }
                else // If the spot is taken
                {
                    Destroy(gameObject);
                }
            }
        }
        else
        {
            if (originalPiece)
            {
                transform.rotation = standardRotation;
                transform.position = currentPosition;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

    IEnumerator CheckBelow()
    {
        yield return new WaitForSeconds(Time.fixedDeltaTime);
        RaycastHit hit;
        if (Physics.Raycast(transform.position + new Vector3(0, 1, 0), -transform.up, out hit, Mathf.Infinity, boardMask))
        {
            Debug.Log($"hit {hit.transform.name}");
            space = hit.transform.GetComponent<BoardSpace>().space;
            Debug.Log($"Setting {name} to space {space}");
            Chessboard.chessboard.board[space.Item1, space.Item2] = this;
        }
    }
}
