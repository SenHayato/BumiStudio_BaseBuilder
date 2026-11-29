
using UnityEngine;

namespace SenHayato.Runtime
{
    public class GridVisualizer : MonoBehaviour
    {
        [Header("Grid Reference")]
        [SerializeField] private GridManager _gridManager;

        [Header("Visual Settings")]
        [SerializeField] private Color _gridColor = new Color(1, 1, 1, 0.3f);
        [SerializeField] private float _lineWidth = 0.025f;
        [SerializeField] private int _sortingOrder = 10;

        private void Start()
        {
            DrawGrid();
        }

        private void DrawGrid()
        {
            Vector2 origin = transform.position;

            // Vertical Lines
            for (int x = 0; x <= _gridManager.GridSize.x; x++)
            {
                Vector2 start = origin + new Vector2(
                    x * _gridManager.CellSize, 0
                );

                Vector2 end = start + new Vector2(
                    0, _gridManager.GridSize.y * _gridManager.CellSize
                );

                CreateLine(start, end);
            }

            // Horizontal Lines
            for (int y = 0; y <= _gridManager.GridSize.y; y++)
            {
                Vector2 start = origin + new Vector2(
                    0, y * _gridManager.CellSize
                );

                Vector2 end = start + new Vector2(
                    _gridManager.GridSize.x * _gridManager.CellSize, 0
                );

                CreateLine(start, end);
            }
        }

        private void CreateLine(Vector2 start, Vector2 end)
        {
            GameObject lineObject = new GameObject("Grid Line");

            lineObject.transform.SetParent(transform);

            LineRenderer line = lineObject.AddComponent<LineRenderer>();

            line.positionCount = 2;
            line.useWorldSpace = true;

            line.SetPosition(0, start);
            line.SetPosition(1, end);

            line.startWidth = _lineWidth;
            line.endWidth = _lineWidth;

            line.startColor = _gridColor;
            line.endColor = _gridColor;

            line.sortingOrder = _sortingOrder;

            line.material = new Material(
                Shader.Find("Sprites/Default")
            );
        }
    }
}
