using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARSessionResetter : MonoBehaviour
{
    public ARSession arSession;

    public void ResetARSession()
    {
        StartCoroutine(ResetRoutine());
    }

    IEnumerator ResetRoutine()
    {
        arSession.Reset();
        yield return null;
    }
}