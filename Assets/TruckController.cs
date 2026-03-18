using UnityEngine;
using System.Collections.Generic;

public class TruckController : MonoBehaviour
{
    public float speed = 0.5f;       
    private List<Transform> targets = new List<Transform>();
    private int currentTargetIndex = 0;
    private bool isMoving = false;

    void Start()
    {
        Invoke("StartMoving", 2f); 
    }

    public void StartMoving()
    {
        GameObject[] cans = GameObject.FindGameObjectsWithTag("TrashCan");
        
        if (cans.Length == 0)
        {
            Debug.LogWarning("找不到任何垃圾桶！请检查垃圾桶的 Tag 是不是拼错了。");
            return;
        }

        targets.Clear();
        foreach (GameObject can in cans)
        {
            targets.Add(can.transform);
        }

        Debug.Log("找到了 " + targets.Count + " 个垃圾桶，准备发车！");
        
        currentTargetIndex = 0;
        isMoving = true;
    }

    void Update()
    {
        if (isMoving && currentTargetIndex < targets.Count)
        {
            Transform currentTarget = targets[currentTargetIndex];
            
            if (currentTarget == null)
            {
                currentTargetIndex++;
                return;
            }

            // 获取目标坐标
            Vector3 targetPosition = currentTarget.position;
            
            // 计算车到目标的【水平方向向量】
            Vector3 directionToTarget = targetPosition - transform.position;
            
            // 【核心修改1】：强制抹掉 Y 轴的高度差，只在 XZ 平面上算方向
            directionToTarget.y = 0; 

            // 如果车子和目标还有距离，就开始旋转和移动
            if (directionToTarget.sqrMagnitude > 0.001f)
            {
                // 【核心修改2】：使用 LookRotation，并明确指定 "Up" 方向为世界坐标的正上方 (Vector3.up)
                // 这样无论父物体怎么翻转，车头永远在水平面上平滑旋转
                Quaternion targetRotation = Quaternion.LookRotation(directionToTarget, Vector3.up);
                
                // 让车头平滑转过去，而不是瞬间闪现（如果你想瞬间转过去，就把这行改成 transform.rotation = targetRotation;）
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);

                // 向目标移动
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
            }

            // 计算水平距离（忽略高度差）
            targetPosition.y = transform.position.y;
            if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
            {
                Debug.Log("到达了第 " + (currentTargetIndex + 1) + " 个垃圾桶！前往下一个...");
                currentTargetIndex++; 
            }
        }
        else if (isMoving && currentTargetIndex >= targets.Count)
        {
            Debug.Log("所有垃圾桶收集完毕！卡车下班。");
            isMoving = false;
        }
    }

    // 【核心修改3】：局部坐标和全局坐标的双重保险
    void LateUpdate()
    {
        // 不管车怎么走，我们强制让它的局部 X 和 Z 旋转（相对父物体的俯仰和倾斜）归零。
        // 因为在 AR 中，图片（父物体）本身就是平放在桌面的。
        Vector3 localEuler = transform.localEulerAngles;
        transform.localEulerAngles = new Vector3(0, localEuler.y, 0);
        
        // （可选）如果你发现连父物体（图片）都被 AR 引擎判定为歪的，
        // 那么你需要解开下面的注释，强行把世界坐标的 X 和 Z 压平：
        // Vector3 worldEuler = transform.eulerAngles;
        // transform.eulerAngles = new Vector3(0, worldEuler.y, 0);
    }
}
