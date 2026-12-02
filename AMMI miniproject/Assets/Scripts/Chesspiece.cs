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

    private void Start()
    {
        enemy = GameObject.Find("Enemy").GetComponent<Enemy>();
        currentPosition = transform.position;
        standardRotation = transform.rotation;
        StartCoroutine(CheckBelow());
        offsetY = transform.lossyScale.y * 0.5f;
    }

    public void MovePiece(BoardSpace boardSpace)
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
            enemy.MoveRandomPiece();
        }
        else
        {
            Debug.Log("Illegal Move!!");
            transform.rotation = standardRotation;
            transform.position = currentPosition;
            // Check if you are allowed to cheat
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
