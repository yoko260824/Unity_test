using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UIPanelGameOver : MonoBehaviour, IMenu
{
    [SerializeField] private Button btnClose;

    [SerializeField] private Text txtResult;

    private UIMainManager m_mngr;

    private void Awake()
    {
        btnClose.onClick.AddListener(OnClickClose);
    }

    private void OnDestroy()
    {
        if (btnClose) btnClose.onClick.RemoveAllListeners();
    }

    private void OnClickClose()
    {
        m_mngr.ShowMainMenu();
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }

    public void Setup(UIMainManager mngr)
    {
        m_mngr = mngr;
    }

    public void Show()
    {
        UpdateResultText();
        this.gameObject.SetActive(true);
    }

    private void UpdateResultText()
    {
        if (txtResult == null)
        {
            txtResult = GetComponentsInChildren<Text>(true).FirstOrDefault(x => x.GetComponentInParent<Button>() == null);
        }

        if (txtResult) txtResult.text = m_mngr.LastGameWon ? "LEVEL WIN" : "GAME OVER!";
    }
}
