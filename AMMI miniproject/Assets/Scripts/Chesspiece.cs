using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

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
    GameObject judgeEye;

    private void Start()
    {
        enemy = GameObject.Find("Enemy").GetComponent<Enemy>();
        magicBox = GameObject.FindGameObjectWithTag("Empty").GetComponent<MagicBox>();
        judgeEye = GameObject.Find("Sclera");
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
                    Chessboard.chessboard.board[space.Item1, space.Item2] = null;
                    space = boardSpace.space;
                    Chessboard.chessboard.board[space.Item1, space.Item2] = this;
                    transform.rotation = standardRotation;
                    transform.position = boardSpace.transform.position + new Vector3(0, offsetY, 0);
                    currentPosition = transform.position;
                    firstMove = false;
                    StartCoroutine(enemy.MovePieceAfterDelay());
                }
                else // Illegal move so piece returns
                {
                    transform.rotation = standardRotation;
                    transform.position = currentPosition;
                }
            }
            else
            {
                if (Chessboard.chessboard.board[boardSpace.space.Item1, boardSpace.space.Item2] == null && Chessboard.chessboard.canCheat)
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
                else if (Chessboard.chessboard.board[boardSpace.space.Item1, boardSpace.space.Item2] == null && !Chessboard.chessboard.canCheat) // Getting caught cheating
                {
                    Chessboard.chessboard.board[space.Item1, space.Item2] = null;
                    space = boardSpace.space;
                    Chessboard.chessboard.board[space.Item1, space.Item2] = this;
                    standardRotation.eulerAngles = new Vector3(0, 0, 0);
                    transform.rotation = standardRotation;
                    transform.position = boardSpace.transform.position + new Vector3(0, offsetY, 0);
                    currentPosition = transform.position;
                    magicBox.CloseBox();
                    StartCoroutine(GotCaught());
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
            space = hit.transform.GetComponent<BoardSpace>().space;
            Chessboard.chessboard.board[space.Item1, space.Item2] = this;
        }
    }

    IEnumerator GotCaught() // Got caught so game restarts
    {
        judgeEye.GetComponent <MeshRenderer>().material.color = Color.red;
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
