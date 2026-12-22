using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    void Update()
    {
        // 1. 获取鼠标世界坐标
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0f;

        // 2. 计算玩家到鼠标的方向
        Vector2 dir = ((Vector2)mouseWorld - (Vector2)transform.position).normalized;

        // 3. 计算角度并旋转（假设你的素材原始朝向是朝右的）
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}