using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class RiverGameManager : MonoBehaviour
{
    [Header("=== 遊戲數值設定 ===")]
    [Tooltip("按幾次丟垃圾會讓遊戲結束（預設 6 次，對應 6 隻魚）")]
    public int maxPollution = 6;
    private int currentPollution = 0; // 目前汙染程度 (0 = 最乾淨)
    private bool isGameOver = false;

    [Header("=== 場景物件綁定 ===")]
    [Tooltip("把場景裡所有的魚拖進這個清單")]
    public List<GameObject> fishList = new List<GameObject>();
    [Tooltip("把場景裡所有垃圾拖進這個清單（可留空）")]
    public List<GameObject> trashList = new List<GameObject>();
    [Tooltip("河道裡那塊半透明水體的 Renderer")]
    public Renderer waterRenderer;

    [Header("=== 水質顏色設定 ===")]
    public Color cleanWaterColor = new Color(0.2f, 0.75f, 0.85f, 0.45f); // 清澈青藍
    public Color dirtyWaterColor = new Color(0.28f, 0.25f, 0.15f, 0.88f); // 混濁深褐

    [Header("=== UI 綁定 ===")]
    public Slider cleanlinessSlider;    // 河水乾淨程度進度條
    public GameObject gameOverPanel;    // 遊戲結束面板（含「遊戲結束」文字與重來按鈕）

    void Start()
    {
        // 如果沒手動填 maxPollution，就自動用魚的數量當作上限
        if (fishList.Count > 0)
        {
            maxPollution = fishList.Count;
        }
        ResetGame();
    }

    // 綁定給「亂丟垃圾」按鈕 (BtnLittering01) 的 OnClick 事件
    public void OnClickLittering()
    {
        if (isGameOver) return;

        currentPollution++;
        if (currentPollution > maxPollution)
        {
            currentPollution = maxPollution;
        }

        UpdateRiverState();

        // 檢查是否所有魚都消失了（遊戲結束）
        if (currentPollution >= maxPollution)
        {
            TriggerGameOver();
        }
    }

    // 綁定給「環保」按鈕 (BtnEf01) 的 OnClick 事件
    public void OnClickEcoFriendly()
    {
        if (isGameOver) return;

        currentPollution--;
        if (currentPollution < 0)
        {
            currentPollution = 0;
        }

        UpdateRiverState();
    }

    // 綁定給「重新開始」按鈕 (BtnRestart) 的 OnClick 事件
    public void ResetGame()
    {
        isGameOver = false;
        currentPollution = 0;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateRiverState();
    }

    // 統一更新魚群、垃圾、水色與進度條
    private void UpdateRiverState()
    {
        // 1. 計算還應該活著幾隻魚
        int targetFishCount = Mathf.RoundToInt(
            fishList.Count * (1f - (float)currentPollution / maxPollution)
        );
        for (int i = 0; i < fishList.Count; i++)
        {
            if (fishList[i] != null)
            {
                fishList[i].SetActive(i < targetFishCount);
            }
        }

        // 2. 計算應該出現幾個垃圾
        int targetTrashCount = Mathf.RoundToInt(
            trashList.Count * ((float)currentPollution / maxPollution)
        );
        for (int i = 0; i < trashList.Count; i++)
        {
            if (trashList[i] != null)
            {
                trashList[i].SetActive(i < targetTrashCount);
            }
        }

        // 3. 更新水質顏色（根據汙染比例漸變）
        if (waterRenderer != null)
        {
            float t = (float)currentPollution / maxPollution;
            waterRenderer.material.color = Color.Lerp(cleanWaterColor, dirtyWaterColor, t);
        }

        // 4. 更新「河水乾淨程度」進度條 (1 = 全滿最乾淨, 0 = 全空最髒)
        if (cleanlinessSlider != null)
        {
            cleanlinessSlider.value = 1f - ((float)currentPollution / maxPollution);
        }
    }

    private void TriggerGameOver()
    {
        isGameOver = true;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
}