using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARGameManager : MonoBehaviour
{
    private ARTrackedImageManager imageManager;

    public GameObject trashCanPrefab; 
    public GameObject truckPrefab;    

    private Dictionary<string, GameObject> spawnedObjects = new Dictionary<string, GameObject>();

    void Awake()
    {
        imageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable() { imageManager.trackedImagesChanged += OnImagesChanged; }
    void OnDisable() { imageManager.trackedImagesChanged -= OnImagesChanged; }

    private void OnImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        // 1. 扫到新图片时
        foreach (ARTrackedImage trackedImage in args.added)
        {
            string imgName = trackedImage.referenceImage.name;
            GameObject prefabToSpawn = null;

            if (imgName == "TruckStart") 
            {
                prefabToSpawn = truckPrefab;
            }
            else if (imgName.StartsWith("Can")) 
            {
                prefabToSpawn = trashCanPrefab;
            }

            if (prefabToSpawn != null)
            {
                if (!spawnedObjects.ContainsKey(imgName))
                {
                    // 【改回子物体绑定】：这是防止乱飞的唯一真理，AR引擎会自动帮你修正锚点！
                    GameObject newObj = Instantiate(prefabToSpawn, trackedImage.transform.position, trackedImage.transform.rotation);
                    newObj.transform.parent = trackedImage.transform; 
                    
                    // 确保相对坐标是归零的
                    newObj.transform.localPosition = Vector3.zero;
                    newObj.transform.localRotation = Quaternion.identity;
                    
                    spawnedObjects.Add(imgName, newObj);
                    Debug.Log("成功生成了: " + imgName);
                }
            }
        }

        // 2. 图片移动或丢失时
        foreach (ARTrackedImage trackedImage in args.updated)
        {
            string imgName = trackedImage.referenceImage.name;
            
            if (spawnedObjects.ContainsKey(imgName))
            {
                // AR Foundation 在 TrackingState.Limited 时，依然会把 trackedImage 留在一个它认为合理的世界坐标。
                // 因为我们的模型是 trackedImage 的子物体，只要我们【不隐藏它】，它就不会乱飞。
                
                if (trackedImage.trackingState == TrackingState.Tracking)
                {
                    // 镜头正常看着卡片：确保显示
                    if (!spawnedObjects[imgName].activeSelf)
                    {
                        spawnedObjects[imgName].SetActive(true);
                    }
                }
                else if (trackedImage.trackingState == TrackingState.Limited || trackedImage.trackingState == TrackingState.None)
                {
                    // 镜头移开卡片：
                    // 什么都不做！千万不要 SetActive(false)
                    // AR 会把卡片的 Transform 冻结在最后一个合法坐标，子物体自然也就稳稳停在原处了。
                }
            }
        }
    }
}
