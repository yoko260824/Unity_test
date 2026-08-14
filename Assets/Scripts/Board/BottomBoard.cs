using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BottomBoard
{
    private const int BottomSize = 5;

    private int boardSizeX;
    private int boardSizeY;
    private int m_matchMin;
    private Cell[,] m_cells;
    private List<Cell> m_bottomCells = new List<Cell>();
    private Dictionary<Item, Cell> m_originalCells = new Dictionary<Item, Cell>();
    private Transform m_root;
    private GameObject m_cellPrefab;

    public BottomBoard(Transform transform, GameSettings gameSettings)
    {
        m_root = transform;
        m_matchMin = gameSettings.MatchesMin;
        boardSizeX = gameSettings.BoardSizeX;
        boardSizeY = gameSettings.BoardSizeY;
        m_cells = new Cell[boardSizeX, boardSizeY];
        CreateBoard();
    }

    private void CreateBoard()
    {
        m_cellPrefab = Resources.Load<GameObject>(Constants.PREFAB_CELL_BACKGROUND);
        Vector3 origin = new Vector3(-boardSizeX * 0.5f + 0.5f, -boardSizeY * 0.5f + 0.5f, 0f);

        for (int x = 0; x < boardSizeX; x++)
        {
            for (int y = 0; y < boardSizeY; y++)
            {
                m_cells[x, y] = CreateCell(origin + new Vector3(x, y, 0f), x, y);
            }
        }

        Vector3 bottomOrigin = new Vector3(-BottomSize * 0.5f + 0.5f, origin.y - 1.5f, 0f);
        for (int i = 0; i < BottomSize; i++)
        {
            m_bottomCells.Add(CreateCell(bottomOrigin + new Vector3(i, 0f, 0f), i, -1));
        }
    }

    private Cell CreateCell(Vector3 position, int x, int y)
    {
        GameObject go = GameObject.Instantiate(m_cellPrefab);
        go.transform.position = position;
        go.transform.SetParent(m_root);

        Cell cell = go.GetComponent<Cell>();
        cell.Setup(x, y);
        return cell;
    }

    internal void Fill()
    {
        List<NormalItem.eNormalType> types = CreateItemTypes(boardSizeX * boardSizeY);
        int index = 0;

        for (int x = 0; x < boardSizeX; x++)
        {
            for (int y = 0; y < boardSizeY; y++)
            {
                NormalItem item = new NormalItem();
                item.SetType(types[index++]);
                item.SetView();
                item.SetViewRoot(m_root);

                m_cells[x, y].Assign(item);
                m_cells[x, y].ApplyItemPosition(false);
            }
        }
    }

    private List<NormalItem.eNormalType> CreateItemTypes(int count)
    {
        NormalItem.eNormalType[] normalTypes = (NormalItem.eNormalType[])Enum.GetValues(typeof(NormalItem.eNormalType));
        List<NormalItem.eNormalType> types = new List<NormalItem.eNormalType>();

        for (int group = 0; group < count / m_matchMin; group++)
        {
            NormalItem.eNormalType type = normalTypes[group % normalTypes.Length];
            for (int i = 0; i < m_matchMin; i++) types.Add(type);
        }

        for (int i = 0; i < types.Count; i++)
        {
            int rnd = UnityEngine.Random.Range(i, types.Count);
            NormalItem.eNormalType temp = types[i];
            types[i] = types[rnd];
            types[rnd] = temp;
        }

        return types;
    }

    internal bool MoveToBottom(Cell from, Action callback)
    {
        Cell to = m_bottomCells.FirstOrDefault(x => x.IsEmpty);
        if (to == null) return false;

        Item item = from.Item;
        m_originalCells[item] = from;
        from.Free();
        to.Assign(item);
        item.View.DOMove(to.transform.position, 0.2f).OnComplete(() => callback());
        return true;
    }

    internal bool MoveBackToBoard(Cell from, Action callback)
    {
        if (!IsBottomCell(from) || from.Item == null) return false;

        Item item = from.Item;
        Cell to = m_originalCells.ContainsKey(item) ? m_originalCells[item] : null;
        if (to == null || !to.IsEmpty) return false;

        from.Free();
        to.Assign(item);
        m_originalCells.Remove(item);
        item.View.DOMove(to.transform.position, 0.2f).OnComplete(() => callback());
        return true;
    }

    internal void ClearBottomMatches()
    {
        foreach (Cell cell in m_bottomCells)
        {
            if (cell.Item == null) continue;

            List<Cell> matches = m_bottomCells.Where(x => x.Item != null && x.Item.IsSameType(cell.Item)).ToList();
            if (matches.Count != m_matchMin) continue;

            foreach (Cell match in matches)
            {
                m_originalCells.Remove(match.Item);
                match.ExplodeItem();
            }
            return;
        }
    }

    internal bool HasBoardItems()
    {
        for (int x = 0; x < boardSizeX; x++)
        {
            for (int y = 0; y < boardSizeY; y++)
            {
                if (!m_cells[x, y].IsEmpty) return true;
            }
        }

        return false;
    }

    internal bool IsBoardCell(Cell cell)
    {
        return cell.BoardX >= 0 && cell.BoardX < boardSizeX && cell.BoardY >= 0 && cell.BoardY < boardSizeY;
    }

    internal bool IsBottomCell(Cell cell)
    {
        return m_bottomCells.Contains(cell);
    }

    internal bool IsBottomFull()
    {
        return m_bottomCells.All(x => !x.IsEmpty);
    }

    internal Cell GetWinCell()
    {
        foreach (Cell bottomCell in m_bottomCells)
        {
            if (bottomCell.Item == null) continue;

            Cell cell = GetBoardCellSameType(bottomCell.Item);
            if (cell != null) return cell;
        }

        return GetBoardCells()
            .Where(x => x.Item != null)
            .GroupBy(x => ((NormalItem)x.Item).ItemType)
            .Where(x => x.Count() >= m_matchMin)
            .Select(x => x.First())
            .FirstOrDefault();
    }

    internal Cell GetLoseCell()
    {
        return GetBoardCells()
            .Where(x => x.Item != null)
            .FirstOrDefault(x => GetBottomCount(x.Item) < m_matchMin - 1);
    }

    private Cell GetBoardCellSameType(Item item)
    {
        return GetBoardCells().FirstOrDefault(x => x.Item != null && x.Item.IsSameType(item));
    }

    private int GetBottomCount(Item item)
    {
        return m_bottomCells.Count(x => x.Item != null && x.Item.IsSameType(item));
    }

    private List<Cell> GetBoardCells()
    {
        List<Cell> cells = new List<Cell>();
        for (int x = 0; x < boardSizeX; x++)
        {
            for (int y = 0; y < boardSizeY; y++) cells.Add(m_cells[x, y]);
        }

        return cells;
    }

    public void Clear()
    {
        for (int x = 0; x < boardSizeX; x++)
        {
            for (int y = 0; y < boardSizeY; y++) ClearCell(m_cells[x, y]);
        }

        foreach (Cell cell in m_bottomCells) ClearCell(cell);
    }

    private void ClearCell(Cell cell)
    {
        if (cell == null) return;
        cell.Clear();
        GameObject.Destroy(cell.gameObject);
    }
}
