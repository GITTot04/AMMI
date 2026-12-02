using UnityEngine;

public class King : MonoBehaviour
{
    private void OnDestroy()
    {
        switch (GetComponent<Chesspiece>().pieceColor)
        {
            case "Black":
                Debug.Log("White won");
                break;
            case "White":
                Debug.Log("Black won");
                break;
            default:
                break;
        }
        Time.timeScale = 0;
    }
}
