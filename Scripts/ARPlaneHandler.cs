using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARPlaneHandler : MonoBehaviour
{

    public ARPlaneManager arPlaneManager;
    public bool hidePlanes = false;


    void OnEnable()
    {
    }

    void OnDisable()
    {
    }

    public void HideAllPlanes()
    {
        if (hidePlanes == false) return;

        foreach (var plane in arPlaneManager.trackables)
        {
            plane.gameObject.SetActive(false);
        }
    }
}
