using UnityEngine;
using SenHayato.Core;

namespace SenHayato.Runtime
{
    public class BuildingPlacement : MonoBehaviour
    {
        [SerializeField] private GridManager _gridManager;

        [SerializeField] private BuildingData _selectedBuilding;
        [SerializeField] private BuildingPreview _currentPreview;
        [SerializeField] private Transform _rootPlacement;

        private Vector2Int currentGridPosition;
        private bool canPlace;

        private Camera mainCamera;

        private void Awake()
        {
            mainCamera = Camera.main;
        }

        private void Update()
        {
            if (_selectedBuilding == null)
                return;

            UpdatePreview();

            if (Input.GetMouseButtonDown(0) && canPlace)
            {
                PlaceBuilding();
            }

            if (Input.GetMouseButtonDown(1))
            {
                CancelPlacement();
            }
        }

        public void SelectBuilding(BuildingData buildingData)
        {
            CancelPlacement();

            _selectedBuilding = buildingData;

            GameObject preview = Instantiate(
                _selectedBuilding.PreviewPrefab, _rootPlacement
            );

            _currentPreview = preview.GetComponent<BuildingPreview>();
        }

        private void UpdatePreview()
        {
            Vector3 mousePosition = mainCamera.ScreenToWorldPoint(
                Input.mousePosition
            );

            Vector2Int gridPosition = _gridManager.WorldToGrid(
                mousePosition
            );

            currentGridPosition = gridPosition;

            Vector2 worldPosition = _gridManager.GridToWorld(gridPosition);

            Vector2 buildingOffset = new Vector2(
                _selectedBuilding.Size.x,
                _selectedBuilding.Size.y
            ) * _gridManager.CellSize * 0.5f;

            _currentPreview.transform.position =
                worldPosition + buildingOffset;

            canPlace = _gridManager.CanPlaceBuilding(
                gridPosition,
                _selectedBuilding.Size
            );

            _currentPreview.SetValidity(canPlace);
        }

        private void PlaceBuilding()
        {
            Vector2 worldPosition =
                _gridManager.GridToWorld(currentGridPosition);

            Vector2 offset = new Vector2(
                _selectedBuilding.Size.x,
                _selectedBuilding.Size.y
            ) * _gridManager.CellSize * 0.5f;

            Instantiate(
                _selectedBuilding.BuildingPrefab,
                worldPosition + offset,
                Quaternion.identity, _gridManager.BasePlace
            );

            _gridManager.SetBuildingOccupied(
                currentGridPosition,
                _selectedBuilding.Size,
                true
            );
        }

        public void CancelPlacement()
        {
            if (_currentPreview != null)
                Destroy(_currentPreview.gameObject);

            _currentPreview = null;
            _selectedBuilding = null;
        }
    }
}

