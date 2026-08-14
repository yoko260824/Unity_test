using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public event Action<eStateGame> StateChangedAction = delegate { };

    public enum eLevelMode
    {
        TIMER,
        MOVES
    }

    public enum eStateGame
    {
        SETUP,
        MAIN_MENU,
        GAME_STARTED,
        PAUSE,
        GAME_OVER,
    }

    private eStateGame m_state;
    private bool m_lastGameWon;

    public bool LastGameWon { get { return m_lastGameWon; } }

    public eStateGame State
    {
        get { return m_state; }
        private set
        {
            m_state = value;

            StateChangedAction(m_state);
        }
    }


    private GameSettings m_gameSettings;


    private BoardController m_boardController;

    private BottomBoardController m_bottomBoardController;

    private UIMainManager m_uiMenu;

    private LevelCondition m_levelCondition;

    private void Awake()
    {
        State = eStateGame.SETUP;

        m_gameSettings = Resources.Load<GameSettings>(Constants.GAME_SETTINGS_PATH);

        m_uiMenu = FindObjectOfType<UIMainManager>();
        m_uiMenu.Setup(this);
    }

    void Start()
    {
        State = eStateGame.MAIN_MENU;
    }

    // Update is called once per frame
    void Update()
    {
        if (m_boardController != null) m_boardController.Update();
        if (m_bottomBoardController != null) m_bottomBoardController.Update();
    }


    internal void SetState(eStateGame state)
    {
        State = state;

        if(State == eStateGame.PAUSE)
        {
            DOTween.PauseAll();
        }
        else
        {
            DOTween.PlayAll();
        }
    }

    public void LoadLevel(eLevelMode mode)
    {
        LoadBottomLevel(BottomBoardController.eAutoMode.NONE);
    }

    public void LoadAutoWinLevel()
    {
        LoadBottomLevel(BottomBoardController.eAutoMode.WIN);
    }

    public void LoadAutoLoseLevel()
    {
        LoadBottomLevel(BottomBoardController.eAutoMode.LOSE);
    }

    public void LoadTimeAttackLevel()
    {
        LoadBottomLevel(BottomBoardController.eAutoMode.TIME_ATTACK);
    }

    private void LoadBottomLevel(BottomBoardController.eAutoMode autoMode)
    {
        m_bottomBoardController = new GameObject("BottomBoardController").AddComponent<BottomBoardController>();

        Text conditionView = m_uiMenu.GetLevelConditionView();
        if (conditionView && autoMode != BottomBoardController.eAutoMode.TIME_ATTACK) conditionView.text = string.Empty;

        m_bottomBoardController.StartGame(this, m_gameSettings, autoMode, conditionView);

        State = eStateGame.GAME_STARTED;
    }

    public void GameOver()
    {
        GameOver(false);
    }

    public void GameOver(bool isWin)
    {
        StartCoroutine(WaitBoardController());
        m_lastGameWon = isWin;
    }

    internal void ClearLevel()
    {
        if (m_boardController)
        {
            m_boardController.Clear();
            Destroy(m_boardController.gameObject);
            m_boardController = null;
        }

        if (m_bottomBoardController)
        {
            m_bottomBoardController.Clear();
            Destroy(m_bottomBoardController.gameObject);
            m_bottomBoardController = null;
        }

        if (m_levelCondition != null)
        {
            Destroy(m_levelCondition);
            m_levelCondition = null;
        }
    }

    private IEnumerator WaitBoardController()
    {
        while (m_bottomBoardController != null && m_bottomBoardController.IsBusy)
        {
            yield return new WaitForEndOfFrame();
        }

        yield return new WaitForSeconds(1f);

        State = eStateGame.GAME_OVER;

        if (m_levelCondition != null)
        {
            m_levelCondition.ConditionCompleteEvent -= GameOver;

            Destroy(m_levelCondition);
            m_levelCondition = null;
        }
    }
}
