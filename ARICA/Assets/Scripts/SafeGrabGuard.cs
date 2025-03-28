using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SafeGrabGuard : MonoBehaviour
{
    public Collider allowedCollider; 

    private XRGrabInteractable grab;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
    }

    void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrab);
    }

    void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrab);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        var interactorGO = args.interactorObject.transform.gameObject;

        
        Ray ray = new Ray(interactorGO.transform.position, interactorGO.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider != allowedCollider)
            {
                
                if (!hit.collider.CompareTag("Building"))
                {
                    Debug.Log("Grab blocked: not on allowed collider");
                    grab.interactionManager.CancelInteractableSelection((IXRSelectInteractable)grab);
                }
            }
        }
    }
}
