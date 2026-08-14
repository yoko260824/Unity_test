using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BottomBoardController : MonoBehaviour
{
    public enum eAutoMode
    {
        NONE,
        WIN,
        LOSE,
        TIME_ATTACK
    }

    public bool IsBusy { get; private set; }

    private BottomBoard m_board;
    private GameManager m_gameManager;
    private Camera m_cam;
    private bool m_gameOver;
    private eAutoMode m_autoMode;
    private float m_timeLeft;
    private GameSettings m_gameSettings;
    private Text m_txtTime;

    public void StartGame(GameManager gameManager, GameSettings gameSettings, eAutoMode autoMode, Text txtTime)
    {
        m_gameManager = gameManager;
        m_gameSettings = gameSettings;
        m_autoMode = autoMode;
        m_txtTime = txtTime;
        m_gameManager.StateChangedAction += OnGameStateChange;

        m_cam = Camera.main;
        m_board = new BottomBoard(this.transform, gameSettings);
        m_board.Fill();

        if (m_autoMode == eAutoMode.WIN || m_autoMode == eAutoMode.LOSE) StartCoroutine(AutoPlayCoroutine());
        if (m_autoMode == eAutoMode.TIME_ATTACK) StartCoroutine(TimeAttackCoroutine());
    }

    private void OnGameStateChange(GameManager.eStateGame state)
    {
        IsBusy = state == GameManager.eStateGame.PAUSE;
        if (state == GameManager.eStateGame.GAME_OVER) m_gameOver = true;
    }

    public void Update()
    {
        if ((m_autoMode == eAutoMode.WIN || m_autoMode == eAutoMode.LOSE) || m_gameOver || IsBusy || !Input.GetMouseButtonDown(0)) return;

        var hit = Physics2D.Raycast(m_cam.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
        if (hit.collider == null) return;

        Cell cell = hit.collider.GetComponent<Cell>();
        if (cell == null || cell.IsEmpty) return;

        if (m_board.IsBoardCell(cell))
        {
            MoveCell(cell);
        }
        else if (m_autoMode == eAutoMode.TIME_ATTACK && m_board.IsBottomCell(cell))
        {
            MoveBackCell(cell);
        }
    }

    private void MoveCell(Cell cell)
    {
        IsBusy = true;
        if (!m_board.MoveToBottom(cell, OnItemMoved))
        {
            if (m_autoMode == eAutoMode.TIME_ATTACK) IsBusy = false;
            else EndGame(false);
        }
    }

    private void MoveBackCell(Cell cell)
    {
        IsBusy = true;
        if (!m_board.MoveBackToBoard(cell, OnItemReturned)) IsBusy = false;
    }

    private void OnItemMoved()
    {
        m_board.ClearBottomMatches();

        if (!m_board.HasBoardItems())
        {
            EndGame(true);
            return;
        }

        if (m_board.IsBottomFull())
        {
            if (m_autoMode == eAutoMode.TIME_ATTACK) IsBusy = false;
            else EndGame(false);
            return;
        }

        IsBusy = false;
    }

    private IEnumerator AutoPlayCoroutine()
    {
        yield return new WaitForSeconds(0.5f);

        while (!m_gameOver)
        {
            if (IsBusy)
            {
                yield return null;
                continue;
            }

            Cell cell = m_autoMode == eAutoMode.WIN ? m_board.GetWinCell() : m_board.GetLoseCell();
            if (cell == null)
            {
                EndGame(!m_board.HasBoardItems());
                yield break;
            }

            MoveCell(cell);
            yield return new WaitForSeconds(0.5f);
        }
    }

    private IEnumerator TimeAttackCoroutine()
    {
        m_timeLeft = m_gameSettings.LevelTime;
        UpdateTimeText();

        while (!m_gameOver)
        {
            yield return null;

            if (m_gameManager.State != GameManager.eStateGame.GAME_STARTED) continue;

            m_timeLeft -= Time.deltaTime;
            UpdateTimeText();

            if (m_timeLeft <= 0f)
            {
                EndGame(false);
                yield break;
            }
        }
    }

    private void OnItemReturned()
    {
        IsBusy = false;
    }

    private void UpdateTimeText()
    {
        if (m_txtTime) m_txtTime.text = string.Format("TIME:\n{0:00}", Mathf.Max(0f, m_timeLeft));
    }

    private void EndGame(bool isWin = false)
    {
        m_gameOver = true;
        IsBusy = false;
        m_gameManager.GameOver(isWin);
    }

    internal void Clear()
    {
        if (m_board != null) m_board.Clear();
    }

    private void OnDestroy()
    {
        if (m_gameManager != null) m_gameManager.StateChangedAction -= OnGameStateChange;
    }
}
