using UnityEngine;

public class CheckHeadHeight : MonoBehaviour
{
    public bool isHeadUnderDesk;

    private void OnTriggerEnter(Collider other)
    {
        isHeadUnderDesk = true;
    }

    private void OnTriggerExit(Collider other)
    {
        isHeadUnderDesk = false;
    }
}
