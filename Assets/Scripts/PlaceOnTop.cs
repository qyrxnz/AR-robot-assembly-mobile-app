using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class PlaceOnTop : MonoBehaviour
{
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private Transform objectToPlace;
    [SerializeField] private float yOffset = 0.02f;

    private bool isPlaced;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private void Awake()
    {
        if (raycastManager == null)
            raycastManager = GetComponent<ARRaycastManager>();
    }

    private void Update()
    {
        if (isPlaced || Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began)
            return;

        if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            Vector3 placePosition = hitPose.position + Vector3.up * yOffset;
            objectToPlace.position = placePosition;

            Camera cam = Camera.main;
            if (cam != null)
            {
                Vector3 direction = cam.transform.position - objectToPlace.position;
                direction.y = 0f;
                if (direction != Vector3.zero)
                    objectToPlace.rotation = Quaternion.LookRotation(-direction);
            }

            isPlaced = true;
        }
    }
}