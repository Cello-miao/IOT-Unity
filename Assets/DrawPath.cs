using UnityEngine;

[ExecuteInEditMode] // 这行能让它在不运行的时候也能生效
public class DrawPath : MonoBehaviour
{
    void Start()
    {
        LineRenderer lr = GetComponent<LineRenderer>();
        if (lr == null) return;

        // 设置点的数量为 4 个
        lr.positionCount = 4;

        // 手动设定每个点的精确坐标（你可以根据你想要的路线修改数字）
        lr.SetPosition(0, new Vector3(0, 0, 0));       // 起点
        lr.SetPosition(1, new Vector3(0, 0, 1.5f));    // 往前走
        lr.SetPosition(2, new Vector3(1.5f, 0, 1.5f)); // 往右拐
        lr.SetPosition(3, new Vector3(1.5f, 0, 0));    // 往回走
    }
}
