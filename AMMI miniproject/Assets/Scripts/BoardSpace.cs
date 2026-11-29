using UnityEngine;

public class BoardSpace : MonoBehaviour
{
    public int column;
    public int row;
    public (int, int) space;

    private void Start()
    {
        space = (column, row);
    }
}
