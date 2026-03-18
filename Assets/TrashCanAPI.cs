using UnityEngine;

public class TrashCanAPI : MonoBehaviour
{
    // 定义垃圾桶的三个状态，与项目要求一致
    public enum CanState { Empty, Full, Tipped }

    [Header("在Inspector面板手动修改这些状态测试")]
    public CanState trashCan1 = CanState.Empty;
    public CanState trashCan2 = CanState.Empty;
    public CanState trashCan3 = CanState.Empty;

    // 记录卡车是否已经出发
    private bool truckDispatched = false;

    void Update()
    {
        // 持续检查状态：如果所有垃圾桶都不为空 (Empty)
        bool allCansNeedPickup = (trashCan1 != CanState.Empty) && 
                                 (trashCan2 != CanState.Empty) && 
                                 (trashCan3 != CanState.Empty);

        // 如果满足条件且卡车还没出发
        if (allCansNeedPickup && !truckDispatched)
        {
            Debug.Log("所有垃圾桶都已满或倾倒！垃圾车出发！");
            SendGarbageTruck();
            truckDispatched = true; // 避免重复触发
        }
        
        // 如果垃圾桶被清空了，重置卡车状态以便下次触发
        if (!allCansNeedPickup && truckDispatched)
        {
            truckDispatched = false;
        }
    }

    // 处理垃圾车出发的逻辑
    void SendGarbageTruck()
    {
        // TODO: 在这里加上让垃圾车模型移动的代码
        // 比如：TruckController.StartMoving();
        Debug.Log("正在播放卡车移动动画...");
    }
}
