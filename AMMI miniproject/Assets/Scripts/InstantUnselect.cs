using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit;
public class InstantUnselect : MonoBehaviour
{
    public void UnSelect(SelectEnterEventArgs args)
    {
        args.manager.SelectExit(args.interactorObject, gameObject.GetComponent<XRGrabInteractable>());
    }
}
