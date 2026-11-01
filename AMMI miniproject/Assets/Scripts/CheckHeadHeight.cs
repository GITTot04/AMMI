using UnityEngine;

public class CheckHeadHeight : MonoBehaviour
{
    public bool IsHeadUnderDesk;

    private void OnTriggerEnter(Collider other)
    {
        IsHeadUnderDesk = true;
    }

    private void OnTriggerExit(Collider other)
    {
        IsHeadUnderDesk = false;
    }
}
