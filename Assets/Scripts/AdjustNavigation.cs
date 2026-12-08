using Unity.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using ZXing;
using UnityEngine.AI;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class AdjustNavigation : MonoBehaviour
{
    [SerializeField]
    private ARSession session;

  


    [SerializeField]

    public SetNavigationTarget obj;

    [SerializeField]
    private ARSessionOrigin sessionOrigin;

    [SerializeField]
    private ARCameraManager cameraManager;

    [SerializeField]
    private List<Target> navigationTargetObjects = new List<Target>();


    public Texture2D cameraImageTexture;
    private IBarcodeReader reader = new BarcodeReader(); // create a barcode reader instance


    void Start()
    {
       
    }


    private void OnEnable()
    {
        cameraManager.frameReceived += OnCameraFrameReceived;
    }


    private void OnDisable()
    {
        cameraManager.frameReceived -= OnCameraFrameReceived;
    }


    private void OnCameraFrameReceived(ARCameraFrameEventArgs eventArgs)
    {


    }

  

    private void SetTarget(string targetText)
    {
      
        Target currentTarget = navigationTargetObjects.Find(x => x.Name.Equals(targetText));
        if (currentTarget != null)
        {

           
           obj.EnableObjects();
      
     
            // Reset position and rotation of ARSession
            session.Reset();

            // Add offset for recentering
            sessionOrigin.transform.position = currentTarget.PositionObject.transform.position;
            sessionOrigin.transform.rotation = currentTarget.PositionObject.transform.rotation;
        }
    }


}
