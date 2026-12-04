using System.Collections.Generic;
using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.Tilemaps;

[EditorTool("跨层瓦片拖拽工具", typeof(Grid))]
public class MultiLayerDragTool : EditorTool
{
    private bool isSelecting;
    private bool isDragging;
    private Vector3Int startCell;
    private Vector3Int endCell;
    private Vector3Int dragStartCell;
    private Vector3Int lastOffset;
    private BoundsInt selectedBounds;

    private struct TileSnapshot
    {
        public Vector3Int SourcePos;
        public Vector3Int DestPos;
        public TileBase Tile;
        public Matrix4x4 Matrix;
        public Color Color;
        public TileFlags Flags;
    }

    private void OnEnable()
    {
        Undo.undoRedoPerformed += OnUndoRedo;
    }

    private void OnDisable()
    {
        Undo.undoRedoPerformed -= OnUndoRedo;
    }

    private void OnUndoRedo()
    {
        if (this == null) return;

        isSelecting = false;
        isDragging = false;
        lastOffset = Vector3Int.zero;
        selectedBounds = default;
        GUIUtility.hotControl = 0;

        if (target is Grid grid && grid != null)
        {
            Tilemap[] maps = grid.GetComponentsInChildren<Tilemap>();
            foreach (Tilemap map in maps)
            {
                map.RefreshAllTiles();
                if (map.TryGetComponent<TilemapCollider2D>(out var collider))
                {
                    collider.ProcessTilemapChanges();
                }
            }
        }

        SceneView.RepaintAll();
    }

    public override void OnToolGUI(EditorWindow window)
    {
        if (!(window is SceneView) || !(target is Grid grid)) return;

        Event e = Event.current;
        int controlID = GUIUtility.GetControlID(FocusType.Passive);

        if (e.type == EventType.Layout)
        {
            HandleUtility.AddDefaultControl(controlID);
        }

        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
        Plane plane = new Plane(grid.transform.forward, grid.transform.position);
        if (!plane.Raycast(ray, out float dist)) return;
        Vector3Int hoverCell = grid.WorldToCell(ray.GetPoint(dist));

        // 1. 按下左键（忽略 Alt/Ctrl 视角操作），锁定 hotControl
        if (e.type == EventType.MouseDown && e.button == 0 && !e.alt && !e.control && !e.command)
        {
            GUIUtility.hotControl = controlID;

            if (selectedBounds.size != Vector3Int.zero && selectedBounds.Contains(hoverCell))
            {
                isDragging = true;
                dragStartCell = hoverCell;
                lastOffset = Vector3Int.zero;
            }
            else
            {
                isSelecting = true;
                startCell = endCell = hoverCell;
                selectedBounds = new BoundsInt(startCell, Vector3Int.one);
            }

            e.Use();
        }
        // 2. 拖拽中：仅更新选框或预览偏移
        else if (e.type == EventType.MouseDrag && GUIUtility.hotControl == controlID && e.button == 0)
        {
            if (isSelecting)
            {
                endCell = hoverCell;
                Vector3Int min = Vector3Int.Min(startCell, endCell);
                Vector3Int max = Vector3Int.Max(startCell, endCell) + Vector3Int.one;
                selectedBounds = new BoundsInt(min, max - min);
            }
            else if (isDragging)
            {
                lastOffset = hoverCell - dragStartCell;
            }

            window.Repaint();
            e.Use();
        }
        // 3. 松开左键：释放 hotControl 并原子化执行移动与撤销记录
        else if (e.type == EventType.MouseUp && GUIUtility.hotControl == controlID && e.button == 0)
        {
            GUIUtility.hotControl = 0;

            if (isSelecting) isSelecting = false;

            if (isDragging)
            {
                isDragging = false;
                if (lastOffset != Vector3Int.zero)
                {
                    MoveTilesAtomically(grid, selectedBounds, lastOffset);
                    selectedBounds.position += lastOffset;
                }
                lastOffset = Vector3Int.zero;
                window.Repaint();
            }

            e.Use();
        }

        // 仅在 Repaint 阶段绘制选框
        if (e.type == EventType.Repaint && selectedBounds.size != Vector3Int.zero)
        {
            if (isDragging && lastOffset != Vector3Int.zero)
            {
                DrawBounds(grid, selectedBounds, new Color(1f, 0.8f, 0.2f, 0.1f), Color.yellow);
            }

            BoundsInt previewBounds = new BoundsInt(selectedBounds.position + lastOffset, selectedBounds.size);
            DrawBounds(grid, previewBounds, new Color(0.2f, 0.8f, 0.4f, 0.15f), Color.green);
        }
    }

    private void MoveTilesAtomically(Grid grid, BoundsInt sourceBounds, Vector3Int offset)
    {
        Tilemap[] maps = grid.GetComponentsInChildren<Tilemap>();
        if (maps.Length == 0) return;

        // 预先收集所有需要移动的瓦片，避免空操作产生无效撤销记录
        var movePlan = new Dictionary<Tilemap, List<TileSnapshot>>();
        foreach (Tilemap map in maps)
        {
            BoundsInt mapBounds = map.cellBounds;
            if (mapBounds.size == Vector3Int.zero) continue;

            var snapshots = new List<TileSnapshot>();
            for (int x = sourceBounds.xMin; x < sourceBounds.xMax; x++)
            {
                for (int y = sourceBounds.yMin; y < sourceBounds.yMax; y++)
                {
                    Vector3Int srcGridCell = new Vector3Int(x, y, sourceBounds.zMin);
                    Vector3Int dstGridCell = srcGridCell + offset;

                    Vector3Int baseSrcCell = map.WorldToCell(grid.GetCellCenterWorld(srcGridCell));
                    Vector3Int baseDstCell = map.WorldToCell(grid.GetCellCenterWorld(dstGridCell));

                    for (int z = mapBounds.zMin; z < mapBounds.zMax; z++)
                    {
                        Vector3Int srcPos = new Vector3Int(baseSrcCell.x, baseSrcCell.y, z);
                        TileBase tile = map.GetTile(srcPos);
                        if (tile == null) continue;

                        snapshots.Add(new TileSnapshot
                        {
                            SourcePos = srcPos,
                            DestPos = new Vector3Int(baseDstCell.x, baseDstCell.y, z),
                            Tile = tile,
                            Matrix = map.GetTransformMatrix(srcPos),
                            Color = map.GetColor(srcPos),
                            Flags = map.GetTileFlags(srcPos)
                        });
                    }
                }
            }

            if (snapshots.Count > 0)
            {
                movePlan[map] = snapshots;
            }
        }

        if (movePlan.Count == 0) return;

        // 开启独立撤销组，并同时注册 Tilemap 与对应 GameObject
        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();

        var undoTargets = new List<UnityEngine.Object>(movePlan.Count * 2);
        foreach (Tilemap map in movePlan.Keys)
        {
            undoTargets.Add(map);
            undoTargets.Add(map.gameObject);
        }
        Undo.RegisterCompleteObjectUndo(undoTargets.ToArray(), "Drag Multi-Layer Tiles");

        // 执行清除与写入
        foreach (var kvp in movePlan)
        {
            Tilemap map = kvp.Key;
            List<TileSnapshot> snapshots = kvp.Value;

            foreach (TileSnapshot snap in snapshots)
            {
                map.SetTile(snap.SourcePos, null);
            }

            foreach (TileSnapshot snap in snapshots)
            {
                map.SetTile(snap.DestPos, snap.Tile);

                bool restoreTransform = (snap.Flags & TileFlags.LockTransform) == 0;
                bool restoreColor = (snap.Flags & TileFlags.LockColor) == 0;

                if (restoreTransform || restoreColor)
                {
                    map.SetTileFlags(snap.DestPos, TileFlags.None);
                    if (restoreTransform) map.SetTransformMatrix(snap.DestPos, snap.Matrix);
                    if (restoreColor) map.SetColor(snap.DestPos, snap.Color);
                    map.SetTileFlags(snap.DestPos, snap.Flags);
                }
            }

            if (PrefabUtility.IsPartOfPrefabInstance(map))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(map);
            }

            map.RefreshAllTiles();
            if (map.TryGetComponent<TilemapCollider2D>(out var collider))
            {
                collider.ProcessTilemapChanges();
            }
            EditorUtility.SetDirty(map);
        }

        // 强制刷新并封口当前撤销组，防止与下一次拖动合并
        Undo.FlushUndoRecordObjects();
        Undo.SetCurrentGroupName("Drag Multi-Layer Tiles");
        Undo.CollapseUndoOperations(undoGroup);
        Undo.IncrementCurrentGroup();
    }

    private static void DrawBounds(Grid grid, BoundsInt bounds, Color faceColor, Color outlineColor)
    {
        Vector3 minWorld = grid.CellToWorld(bounds.min);
        Vector3 maxWorld = grid.CellToWorld(bounds.max);
        Handles.DrawSolidRectangleWithOutline(
            new Rect(minWorld, maxWorld - minWorld),
            faceColor,
            outlineColor
        );
    }
}