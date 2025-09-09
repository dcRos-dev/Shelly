using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MCSpawner : MonoBehaviour
{

    public GameObject prefab;
    public ARPlaneManager planeManager;
    public GameObject panelJoystick;
    public UnityEvent onMcSpawned;
    public GameObject spawnedObject;
    
    private ARRaycastManager raycastManager;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Touch touch = Input.GetTouch(0);

            if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
            {
                Pose hitPose = hits[0].pose;
                ARPlane hitPlane = planeManager.GetPlane(hits[0].trackableId);

                if (spawnedObject == null)
                {
                    spawnedObject = Instantiate(prefab, hitPose.position, hitPose.rotation);
                    onMcSpawned?.Invoke();
                    panelJoystick.SetActive(true);
                    StartCoroutine(DisablePlanesNextFrame());
                }
                /*
                else
                {
                    spawnedObject.transform.position = hitPose.position;
                    HideAllPlanes();
                    Debug.Log("cambio posizioneee");

                }
                */

                
               

            }
            else
            {
                Debug.Log("Failed Raycast: no plane hit");
            }
        }
    }

    private IEnumerator DisablePlanesNextFrame()
    {
        yield return null;
        //HideAllPlanes();
        HidePlaneVisuals();
    }

    public void HideAllPlanes()
    {
        foreach (var plane in planeManager.trackables)
        {
            plane.gameObject.SetActive(false);
        }

        planeManager.enabled = false;
        this.enabled = false;
    }

    public void HidePlaneVisuals()
    {
        foreach (var plane in planeManager.trackables)
        {
            HideRenderersInGameObject(plane.gameObject);
            foreach (Transform child in plane.transform)
            {
                HideRenderersInGameObject(child.gameObject);
            }
        }
    }

    private void HideRenderersInGameObject(GameObject obj)
    {
        var meshRenderer = obj.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            meshRenderer.enabled = false;
        }

        var lineRenderer = obj.GetComponent<LineRenderer>();
        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }

        var collider = obj.GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
        }

        var planeMeshVisualizer = obj.GetComponent<ARPlaneMeshVisualizer>();
        if (planeMeshVisualizer != null)
        {
            planeMeshVisualizer.enabled = false;
        }
    }


}
