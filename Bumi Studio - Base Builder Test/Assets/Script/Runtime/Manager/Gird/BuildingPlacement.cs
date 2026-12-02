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
        private Vector2Int _currentGridPosition;
        private bool _canPlace;

        private Camera mainCamera;

        private void Awake()
        {
            mainCamera = Camera.main;

            if (mainCamera == null)
            {
                Debug.LogError("BuildingPlacement membutuhkan Camera dengan tag MainCamera.", this);
            }
        }

        private void Update()
        {
            if (_selectedBuilding != null)
            {
                UpdatePreview();

                if (Input.GetMouseButtonDown(0) && _canPlace)
                {
                    PlaceBuilding();
                }

                if (Input.GetMouseButtonDown(1))
                {
                    CancelPlacement();
                }

                return;
            }

            if (Input.GetMouseButtonDown(1))
            {
                TryRemoveBuilding();
            }
        }

        public void SelectBuilding(BuildingData buildingData)
        {
            CancelPlacement();

            if (buildingData == null)
            {
                Debug.LogWarning("BuildingData yang dipilih tidak valid.", this);
                return;
            }

            if (buildingData.PreviewPrefab == null)
            {
                Debug.LogError($"PreviewPrefab untuk {buildingData.BuildingName} belum diisi.", this);
                return;
            }

            if (_rootPlacement == null)
            {
                Debug.LogError("Root Placement belum diisi pada BuildingPlacement.", this);
                return;
            }

            _selectedBuilding = buildingData;

            GameObject preview = Instantiate(_selectedBuilding.PreviewPrefab,
                _rootPlacement);

            preview.transform.localPosition = Vector3.zero;
            preview.transform.localRotation = Quaternion.identity;
            Debug.Log($"preview: {preview.name} di posisi {preview.transform.position}");
            _currentPreview = preview.GetComponent<BuildingPreview>();

            if (_currentPreview == null)
            {
                Debug.LogError("PreviewPrefab harus memiliki komponen BuildingPreview.", preview);
                Destroy(preview);
                _selectedBuilding = null;
            }
        }

        private void UpdatePreview()
        {
            if (mainCamera == null || _gridManager == null || _currentPreview == null)
                return;

            Vector3 mousePosition = mainCamera.ScreenToWorldPoint(
                Input.mousePosition
            );

            Vector2Int gridPosition = _gridManager.WorldToGrid(
                mousePosition
            );

            _currentGridPosition = gridPosition;

            Vector2 worldPosition = _gridManager.GridToWorld(gridPosition);

            Vector2 buildingOffset = new Vector2(
                _selectedBuilding.Size.x,
                _selectedBuilding.Size.y
            ) * _gridManager.CellSize * 0.5f;

            _currentPreview.transform.position =
                worldPosition + buildingOffset;

            _canPlace = _gridManager.CanPlaceBuilding(
                gridPosition,
                _selectedBuilding.Size
            );

            _currentPreview.SetValidity(_canPlace);
        }

        private void PlaceBuilding()
        {
            if (_selectedBuilding == null || _gridManager == null)
                return;

            if (_selectedBuilding.BuildingPrefab == null)
            {
                Debug.LogError($"BuildingPrefab untuk {_selectedBuilding.BuildingName} belum diisi.", this);
                return;
            }

            if (!_gridManager.CanPlaceBuilding(
                    _currentGridPosition,
                    _selectedBuilding.Size))
            {
                _canPlace = false;
                if (_currentPreview != null)
                    _currentPreview.SetValidity(false);
                return;
            }

            Vector2 worldPosition =
                _gridManager.GridToWorld(_currentGridPosition);

            Vector2 offset = new Vector2(
                _selectedBuilding.Size.x,
                _selectedBuilding.Size.y
            ) * _gridManager.CellSize * 0.5f;

            GameObject buildingObject = Instantiate(
                _selectedBuilding.BuildingPrefab,
                worldPosition + offset,
                Quaternion.identity, _gridManager.BasePlace
            );

            Building building = buildingObject.GetComponent<Building>();

            if (building == null)
            {
                Destroy(buildingObject);
                return;
            }

            building.Initialize(
                _currentGridPosition,
                _selectedBuilding.Size
            );

            _gridManager.SetBuildingOccupied(
                _currentGridPosition,
                _selectedBuilding.Size,
                true
            );
            AudioService.Instance.PlaySound(SoundType.Build);
        }

        public void RemoveBuilding(Building building)
        {
            if (building == null)
                return;

            _gridManager.SetBuildingOccupied(
                building.GridPosition,
                building.Size,
                false
            );

            AudioService.Instance.PlaySound(SoundType.Build);
            Destroy(building.gameObject);
        }

        private void TryRemoveBuilding()
        {
            if (mainCamera == null)
                return;

            Vector2 mousePosition = mainCamera.ScreenToWorldPoint(
                Input.mousePosition
            );

            Collider2D collider = Physics2D.OverlapPoint(mousePosition);

            if (collider == null)
                return;

            Building building = collider.GetComponentInParent<Building>();

            if (building != null)
            {
                RemoveBuilding(building);
            }
        }

        public void CancelPlacement()
        {
            if (_currentPreview != null)
                Destroy(_currentPreview.gameObject);

            _currentPreview = null;
            _selectedBuilding = null;
            _canPlace = false;
        }
    }
}

