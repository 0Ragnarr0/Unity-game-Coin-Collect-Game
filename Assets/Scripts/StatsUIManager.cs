using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
//display coin count from GameManager

public class StatsUIManager : MonoBehaviour
{
    //display score from GameManager on top right corner
    //update score when coin is collected
    private TextMeshProUGUI statsText;
    private Canvas canvas;
    void Start()
    {
        canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("StatsCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        GameObject statsObj = new GameObject("StatsText");
        statsObj.transform.SetParent(canvas.transform, false);

        statsText = statsObj.AddComponent<TextMeshProUGUI>();
        statsText.text = "Score: 0";
        statsText.fontSize = 36;
        statsText.color = Color.white;

        RectTransform rectTransform = statsObj.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(1, 1);
        rectTransform.anchorMax = new Vector2(1, 1);
        rectTransform.anchoredPosition = new Vector2(-150, -40);
        rectTransform.sizeDelta = new Vector2(300, 100);

        statsText.alignment = TextAlignmentOptions.TopRight;
    }
    void Update()
    {
        if (statsText != null)
        {
            statsText.text = "Score: " + GameManager.Instance.GetScore();
        }
    }
    
}
