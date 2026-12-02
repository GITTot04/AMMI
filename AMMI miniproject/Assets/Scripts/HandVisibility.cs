using UnityEngine;

public class HandVisibility : MonoBehaviour
{
    public GameObject hand;
    public GameObject line;
    public void ChangeHandVisibility()
    {
        hand.SetActive(!hand.activeSelf);
        line.SetActive(!line.activeSelf);
    }
}
