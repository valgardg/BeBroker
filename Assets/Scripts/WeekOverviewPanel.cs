using UnityEngine;
using TMPro;

public class WeekOverviewPanel : MonoBehaviour
{
    public TMP_Text stockPriceUI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stockPriceUI.text = (PlayerManager.Instance.moneyAmount - 200).ToString("F2");
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ClosePanel()
    {
        Destroy(gameObject);
    }
}
