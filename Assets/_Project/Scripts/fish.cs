using UnityEngine;

public class FishSwim : MonoBehaviour
{
    [Header("游動範圍（以初始位置為中心，本地座標）")]
    public Vector3 swimRange = new Vector3(0.18f, 0.03f, 0.08f);

    [Header("速度與擺尾")]
    public float moveSpeed = 1.1f;
    public float bobSpeed = 2.4f;
    public float tailWiggleAmount = 12f;
    public float tailWiggleSpeed = 8f;

    private Vector3 startLocalPos;
    private Vector3 targetLocalPos;
    private float phaseOffset;

    void Awake()
    {
        startLocalPos = transform.localPosition;
        phaseOffset = Random.Range(0f, 100f);
        PickNewTarget();
    }

    void OnEnable()
    {
        // 重新被環保按鈕叫回來時，重新挑一個目標點避免卡在邊緣
        PickNewTarget();
    }

    void Update()
    {
        // 1. 往目標點移動
        Vector3 desiredPos = Vector3.MoveTowards(transform.localPosition, targetLocalPos, moveSpeed * Time.deltaTime);

        // 2. 加上輕微上下浮動
        float bob = Mathf.Sin((Time.time + phaseOffset) * bobSpeed) * swimRange.y;
        transform.localPosition = new Vector3(desiredPos.x, startLocalPos.y + bob, desiredPos.z);

        // 3. 轉向朝向游動方向（避免魚倒退游）
        Vector3 moveDir = targetLocalPos - transform.localPosition;
        moveDir.y = 0f;
        if (moveDir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir.normalized, Vector3.up);
            float wiggle = Mathf.Sin((Time.time + phaseOffset) * tailWiggleSpeed) * tailWiggleAmount;
            Quaternion finalRot = targetRot * Quaternion.Euler(0f, wiggle, 0f);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, finalRot, 6f * Time.deltaTime);
        }

        // 4. 到達後換下一個點
        if (Vector3.Distance(desiredPos, targetLocalPos) < 0.015f)
        {
            PickNewTarget();
        }
    }

    private void PickNewTarget()
    {
        targetLocalPos = startLocalPos + new Vector3(
            Random.Range(-swimRange.x, swimRange.x),
            0f,
            Random.Range(-swimRange.z, swimRange.z)
        );
    }
}