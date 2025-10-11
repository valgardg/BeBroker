using UnityEngine;
using TMPro;

public class WeekOverviewPanel : MonoBehaviour
{
    public TMP_Text weeklyProfitUi;

    private float startOfWeekAmount = 200f;

    void Awake()
    {
        gameObject.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero;
        gameObject.SetActive(false);
    }

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OpenPanel()
    {
        gameObject.SetActive(true);
        float playerValue = PlayerManager.Instance.CalculatePlayerValue();
        float weeklyProfit = playerValue - startOfWeekAmount;
        weeklyProfitUi.text = "$" + weeklyProfit.ToString("F2");
        startOfWeekAmount = playerValue;
    }

    public void ClosePanel()
    {
        gameObject.SetActive(false);
        GameManager.Instance.UnpauseTime();
    }
}
