
using UnityEngine;
namespace SenHayato.Runtime
{
    public class GridManager : MonoBehaviour
    {
        [Header("Grid Settings")]
        [SerializeField] private Vector2Int _gridSize = new(20, 10);
        [SerializeField] private float _cellSize = 1f;
        public float CellSize => _cellSize;
        public Vector2Int GridSize => _gridSize;
        private bool[,] occupiedCells;
        [SerializeField] private Transform _basePlace;
        public Transform BasePlace => _basePlace;

        private void Awake()
        {
            occupiedCells = new bool[_gridSize.x, _gridSize.y];
        }

        public Vector2Int WorldToGrid(Vector2 worldPosition)
        {
            Vector2 localPosition =
                worldPosition - (Vector2)transform.position;

            int x = Mathf.FloorToInt(localPosition.x / _cellSize);
            int y = Mathf.FloorToInt(localPosition.y /_cellSize);

            return new Vector2Int(x, y);
        }

        public Vector2 GridToWorld(Vector2Int gridPosition)
        {
            return (Vector2)transform.position +
                   new Vector2(
                       gridPosition.x * _cellSize,
                       gridPosition.y * _cellSize
                   );
        }

        public bool CanPlaceBuilding(Vector2Int origin, Vector2Int size)
        {
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    Vector2Int cell = origin + new Vector2Int(x, y);

                    if (!IsCellAvailable(cell))
                        return false;
                }
            }

            return true;
        }

        public bool IsCellAvailable(Vector2Int position)
        {
            if (position.x < 0 || position.y < 0 ||
                position.x >= _gridSize.x ||
                position.y >= _gridSize.y)
            {
                return false;
            }

            return !occupiedCells[position.x, position.y];
        }

        public void SetBuildingOccupied(Vector2Int origin, Vector2Int size, bool occupied)
        {
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    Vector2Int cell = origin + new Vector2Int(x, y);

                    if (cell.x >= 0 && cell.y >= 0 &&
                        cell.x < _gridSize.x &&
                        cell.y < _gridSize.y)
                    {
                        occupiedCells[cell.x, cell.y] = occupied;
                    }
                }
            }
        }


        private void OnDrawGizmos()
        {
            Gizmos.color = Color.gray;

            Vector3 origin = transform.position;

            // Vertical
            for (int x = 0; x <= _gridSize.x; x++)
            {
                Vector3 start = origin + new Vector3(
                    x * _cellSize, 0, 0
                );

                Vector3 end = start + new Vector3(
                    0, _gridSize.y * _cellSize, 0
                );

                Gizmos.DrawLine(start, end);
            }

            // Horizontal
            for (int y = 0; y <= _gridSize.y; y++)
            {
                Vector3 start = origin + new Vector3(
                    0, y * _cellSize, 0
                );

                Vector3 end = start + new Vector3(
                    _gridSize.x * _cellSize, 0, 0
                );

                Gizmos.DrawLine(start, end);
            }
        }

    }
}
