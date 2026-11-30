using System.Globalization;
using UnityEngine;
using ThreeDViewerSteelAssembly.UIs.Menus.Views;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using Unity.VisualScripting;

namespace ThreeDViewerSteelAssembly.SceneControllers
{

    public class MainSceneController : GameSceneController
    {
        private ConfirmView _confirmView;
        private MainView _mainView;
        private enum ActiveModelNavigation
        {
            None,
            Move,
            Rotate
        }

        private enum MeasureNavigation
        {
            None,
            Custom,
        }

        private enum MeasurementSnapType
        {
            Surface,
            Edge,
            Corner
        }

        [SerializeField] private Camera _camera;
        private float _pivotScreenSize = 10f;
        private float _moveSpeed = 0.1f;
        private float _zoomSpeed = 0.01f;
        private float _rotationSpeed = 0.2f;
        private ActiveModelNavigation _activeModelNavigation = ActiveModelNavigation.None;
        private Vector2 _lastMousePos;
        private Vector3 _cameraStartPosition;
        [SerializeField] private GameObject _selectedModel;
        private Vector3 _selectedModelStartPosition;
        private Quaternion _selectedModelStartRotation;
        [SerializeField] private GameObject _pivot;
        private Vector3 _pivotStartPosition;
        private bool _isRotatingDrag;
        [SerializeField] private LineLabelWithDistance _lineLabelWithDistancePrefab;
        private MeasureNavigation _measureNavigation = MeasureNavigation.None;
        private const float MeasurementDragThreshold = 5f;
        private bool _isMeasuringDrag;
        private bool _hasMeasurementDragMoved;
        private Vector2 _measurementDragStartPosition;
        private Vector3 _firstMeasurementPointLocal;

        private List<Vector3> _corners = new();
        private const float CornerPositionTolerance = 0.0001f;
        private const float CornerStraightnessAngle = 15f;
        private const float CornerSnapRadiusPixels = 12f;
        private List<Edge> _edges = new();
        private const float EdgeSnapRadiusPixels = 12f;
        [System.Serializable]
        public class Edge
        {
            public Vector3 start;
            public Vector3 end;
        }

        [SerializeField] private MarkerFollowsPointer _markerFollowsPointer; 

        protected override void Start()
        {
            base.Start();
            _mainView = ShowView(ViewType.mainView) as MainView;
            _mainView.HideMeasureBar();
            _cameraStartPosition = _camera.transform.position;
            _selectedModelStartPosition = _selectedModel.transform.position;
            _selectedModelStartRotation = _selectedModel.transform.rotation;
            UpdatePivotFromViewCenter();
            _pivotStartPosition = _pivot.transform.position;
            _pivot.SetActive(false);
            Top();
            SetEdgeInformationFromSelectedModel();
            SetCornerInformationFromSelectedModel();
            _markerFollowsPointer.EnableMarkerFollowsPointer(false);
        }

        private void Update()
        {
            Custom();
            Move();
            Rotate();
            Zoom();
            if (!_isRotatingDrag)
            {
                UpdatePivotFromViewCenter();
            }

        }

        public void OnOpenConfirmView()
        {
            _confirmView = ShowView(ViewType.confirmView, null, "Mock UI", "No need to implement as mentioned Unity Developer Technical Test", "Cancel") as ConfirmView;
            _measureNavigation = MeasureNavigation.None;
            _isMeasuringDrag = false;
            _mainView.HideMeasureBar();

        }

        public void OnOpenMeasureTool()
        {
            if (_confirmView != null)
            {
                _confirmView.Back();
            }
            _mainView.ShowMeasureBar();
        }

        public void OnMovePressed()
        {
            _activeModelNavigation = ActiveModelNavigation.Move;
            _measureNavigation = MeasureNavigation.None;
            _isMeasuringDrag = false;

        }
        private void Move()
        {
            if (_activeModelNavigation != ActiveModelNavigation.Move || _isMeasuringDrag)
            {
                return;
            }
            var currentMousePos = Mouse.current.position.ReadValue();
            if (!Mouse.current.leftButton.isPressed)
            {
                _lastMousePos = currentMousePos;
                return;
            }


            var delta = currentMousePos - _lastMousePos;
            _camera.transform.position -= (_camera.transform.right * delta.x + _camera.transform.up * delta.y) * _moveSpeed;

            _lastMousePos = currentMousePos;
        }

        public void OnRotatePressed()
        {
            _activeModelNavigation = ActiveModelNavigation.Rotate;
            _measureNavigation = MeasureNavigation.None;
            _isMeasuringDrag = false;
        }

        private void Rotate()
        {
            if (_isMeasuringDrag)
            {
                return;
            }
            if (_activeModelNavigation != ActiveModelNavigation.Rotate)
            {
                _isRotatingDrag = false;
                _pivot.SetActive(false);
                return;
            }
            var currentMousePos = Mouse.current.position.ReadValue();
            if (!Mouse.current.leftButton.isPressed)
            {
                _lastMousePos = currentMousePos;
                _isRotatingDrag = false;
                _pivot.SetActive(false);
                return;
            }

            if (!_isRotatingDrag)
            {
                UpdatePivotFromViewCenter();
                _isRotatingDrag = true;
                _pivot.SetActive(true);
            }
            UpdatePivotScaleSoItAppearsTheSameSizeEvenWhenZoomed();
            var delta = currentMousePos - _lastMousePos;
            RotateObjectAroundCurrentPivot(Vector3.up, delta.x * _rotationSpeed);
            RotateObjectAroundCurrentPivot(Vector3.right, -delta.y * _rotationSpeed);
            _lastMousePos = currentMousePos;
        }
        private void UpdatePivotFromViewCenter()
        {
            var centerRay = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            if (Physics.Raycast(centerRay, out var hit))
            {
                _pivot.transform.position = hit.point;
            }
        }

        private void UpdatePivotScaleSoItAppearsTheSameSizeEvenWhenZoomed()
        {
            float worldDiameter;

            var distance = Vector3.Distance(_camera.transform.position, _pivot.transform.position);
            var verticalWorldHeight = 2f * distance * Mathf.Tan(_camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            worldDiameter = verticalWorldHeight * _pivotScreenSize / Screen.height;


            _pivot.transform.localScale = Vector3.one * worldDiameter;
        }

        public void RotateObjectAlongYAxis()
        {
            RotateObjectAroundCurrentPivot(Vector3.forward, 90);
        }
        public void RotateObjectAlongXAxis()
        {
            RotateObjectAroundCurrentPivot(Vector3.right, 90);
        }

        public void RotateObjectAlongZAxis()
        {
            RotateObjectAroundCurrentPivot(Vector3.up, 180);
        }


        private void RotateObjectAroundCurrentPivot(Vector3 axis, float angle)
        {
            _selectedModel.transform.RotateAround(_pivot.transform.position, axis, angle);
        }

        public void PresetTopView()
        {
            ResetToStartPositionAndRotationZero();
            Top();
        }

        private void Top()
        {
            RotateObjectAroundCurrentPivot(Vector3.right, -90);
        }

        public void PresetSideView()
        {
            ResetToStartPositionAndRotationZero();
            Side();
        }

        private void Side()
        {
            RotateObjectAroundCurrentPivot(Vector3.right, 0f);//I would have thought it was Vector3.up for side view, but in 03_side_view.png, it looks like Vector3.right 0f so I've set it to that.             
        }

        public void PresetDiagonalView()
        {
            ResetToStartPositionAndRotationZero();
            Diagonal();
        }

        private void Diagonal()
        {
            RotateObjectAroundCurrentPivot(Vector3.up, 45f);
            RotateObjectAroundCurrentPivot(Vector3.right, -30f);
        }


        private void Zoom()
        {
            var mouse = Mouse.current;

            float scroll = mouse.scroll.ReadValue().y;


            _camera.transform.position += _camera.transform.forward * scroll * _zoomSpeed;

        }

        public void OnResetPressed()
        {
            Reset();
        }

        private void Reset()
        {
            _camera.transform.position = _cameraStartPosition;
            _pivot.transform.position = _pivotStartPosition;
            _selectedModel.transform.position = _selectedModelStartPosition;
            _selectedModel.transform.rotation = _selectedModelStartRotation;

            Top();
        }

        private void ResetToStartPositionAndRotationZero()
        {
            _camera.transform.position = _cameraStartPosition;
            _pivot.transform.position = _pivotStartPosition;
            _selectedModel.transform.position = _selectedModelStartPosition;
            _selectedModel.transform.rotation = Quaternion.identity;
        }

        public void OnCustomPressed()
        {
            _measureNavigation = MeasureNavigation.Custom;
            _activeModelNavigation = ActiveModelNavigation.None;
            _isMeasuringDrag = false;
            _isRotatingDrag = false;
            _pivot.SetActive(false);
        }

        private void Custom()
        {
            if (_measureNavigation != MeasureNavigation.Custom)
            {
                _markerFollowsPointer.EnableMarkerFollowsPointer(false);
                return;
            }

            var mouse = Mouse.current;
            var screenPosition = mouse.position.ReadValue();
            var hasSelectedModelHit = TryGetSelectedModelHit(screenPosition, out var hit);
            var snappedPoint = Vector3.zero;
            var snapType = MeasurementSnapType.Surface;

            if (hasSelectedModelHit)
            {
                snappedPoint = GetSnappedPoint(screenPosition, hit, out snapType);
                _markerFollowsPointer.transform.position = snappedPoint;
                switch (snapType)
                {
                    case MeasurementSnapType.Corner:
                        _markerFollowsPointer.SetCornerIcon();
                        break;
                    case MeasurementSnapType.Edge:
                        _markerFollowsPointer.SetEdgeIcon();
                        break;
                    default:
                        _markerFollowsPointer.SetSurfaceIcon();
                        break;
                }
                _markerFollowsPointer.EnableMarkerFollowsPointer(true);
            }
            else
            {
                _markerFollowsPointer.EnableMarkerFollowsPointer(false);
            }

            if (mouse.leftButton.wasPressedThisFrame)
            {
                _isMeasuringDrag = hasSelectedModelHit;
                _hasMeasurementDragMoved = false;
                _measurementDragStartPosition = screenPosition;
                if (_isMeasuringDrag)
                {
                    _firstMeasurementPointLocal = _selectedModel.transform.InverseTransformPoint(snappedPoint);
                }
            }

            if (_isMeasuringDrag && mouse.leftButton.isPressed && (screenPosition - _measurementDragStartPosition).sqrMagnitude >= MeasurementDragThreshold * MeasurementDragThreshold)
            {
                _hasMeasurementDragMoved = true;
            }

            if (!mouse.leftButton.wasReleasedThisFrame || !_isMeasuringDrag)
            {
                return;
            }

            _isMeasuringDrag = false;
            if (!_hasMeasurementDragMoved)
            {
                return;
            }

            _hasMeasurementDragMoved = false;
            if (!hasSelectedModelHit)
            {
                return;
            }

            var firstMeasurementPoint = _selectedModel.transform.TransformPoint(_firstMeasurementPointLocal);
            var secondMeasurementPoint = snappedPoint;
            var distanceInMillimeters = Mathf.RoundToInt(Vector3.Distance(firstMeasurementPoint, secondMeasurementPoint) * 1000f);
            var measurement = Instantiate(_lineLabelWithDistancePrefab, _selectedModel.transform);
            var measurementPosition = (firstMeasurementPoint + secondMeasurementPoint) * 0.5f;
            measurement.transform.position = measurementPosition;
            measurement.transform.rotation = Quaternion.LookRotation(measurementPosition - _camera.transform.position, _camera.transform.up);
            measurement.Init(firstMeasurementPoint, secondMeasurementPoint, distanceInMillimeters.ToString(), _camera);

        }

        private bool TryGetSelectedModelHit(Vector2 screenPosition, out RaycastHit selectedModelHit)
        {
            if (!Physics.Raycast(_camera.ScreenPointToRay(screenPosition), out selectedModelHit))
            {
                return false;
            }

            return selectedModelHit.transform == _selectedModel.transform || selectedModelHit.transform.IsChildOf(_selectedModel.transform);
        }

        private void SetCornerInformationFromSelectedModel()
        {
            _corners.Clear();

            var directionsByPosition = new Dictionary<Vector3Int, List<Vector3>>();
            var positionsByKey = new Dictionary<Vector3Int, Vector3>();

            foreach (var edge in _edges)
            {
                AddCornerDirection(edge.start, edge.end - edge.start, directionsByPosition, positionsByKey);
                AddCornerDirection(edge.end, edge.start - edge.end, directionsByPosition, positionsByKey);
            }

            var collinearThreshold = Mathf.Cos(CornerStraightnessAngle * Mathf.Deg2Rad);

            foreach (var entry in directionsByPosition)
            {
                var directions = entry.Value;
                var isCorner = false;

                for (var i = 0; i < directions.Count && !isCorner; i++)
                {
                    for (var j = i + 1; j < directions.Count; j++)
                    {
                        if (Mathf.Abs(Vector3.Dot(directions[i], directions[j])) < collinearThreshold)
                        {
                            isCorner = true;
                            break;
                        }
                    }
                }

                if (isCorner)
                {
                    _corners.Add(positionsByKey[entry.Key]);
                }
            }
        }

        private void AddCornerDirection(Vector3 position, Vector3 direction, Dictionary<Vector3Int, List<Vector3>> directionsByPosition, Dictionary<Vector3Int, Vector3> positionsByKey)
        {
            if (direction.sqrMagnitude < 0.0000001f)
            {
                return;
            }

            direction.Normalize();

            var key = new Vector3Int(Mathf.RoundToInt(position.x / CornerPositionTolerance), Mathf.RoundToInt(position.y / CornerPositionTolerance), Mathf.RoundToInt(position.z / CornerPositionTolerance));
            if (!directionsByPosition.TryGetValue(key, out var directions))
            {
                directions = new List<Vector3>();
                directionsByPosition.Add(key, directions);
                positionsByKey.Add(key, position);
            }

            directions.Add(direction);
        }

        private Vector3 GetCornerSnappedPoint(Vector2 screenCursorPosition, Vector3 fallbackPoint, out bool snappedToCorner)
        {
            var bestPoint = fallbackPoint;
            var bestDistance = CornerSnapRadiusPixels * CornerSnapRadiusPixels;
            snappedToCorner = false;

            foreach (var cornerLocal in _corners)
            {
                var cornerWorld = _selectedModel.transform.TransformPoint(cornerLocal);
                var cornerScreen = _camera.WorldToScreenPoint(cornerWorld);

                if (cornerScreen.z <= 0f)
                {
                    continue;
                }

                var screenDelta = new Vector2(cornerScreen.x, cornerScreen.y) - screenCursorPosition;
                var distance = screenDelta.sqrMagnitude;

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestPoint = cornerWorld;
                    snappedToCorner = true;
                }
            }

            return bestPoint;
        }

        private void SetEdgeInformationFromSelectedModel()
        {
            _edges.Clear();
            MeshFilter[] meshFilters = _selectedModel.GetComponentsInChildren<MeshFilter>();
            foreach (MeshFilter meshFilter in meshFilters)
            {
                Mesh mesh = meshFilter.sharedMesh;
                Vector3[] vertices = mesh.vertices;
                int[] triangles = mesh.triangles;
                Dictionary<(int, int), List<Vector3>> edgeNormals = new();
                for (int i = 0; i < triangles.Length; i += 3)
                {
                    int a = triangles[i];
                    int b = triangles[i + 1];
                    int c = triangles[i + 2];
                    Vector3 normal = Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]).normalized;
                    AddEdge(edgeNormals, a, b, normal);
                    AddEdge(edgeNormals, b, c, normal);
                    AddEdge(edgeNormals, c, a, normal);
                }

                foreach (var entry in edgeNormals)
                {
                    List<Vector3> normals = entry.Value;
                    if (normals.Count > 1 && Vector3.Angle(normals[0], normals[1]) < 25f)
                    {
                        continue;
                    }
                    int startIndex = entry.Key.Item1;
                    int endIndex = entry.Key.Item2;

                    Vector3 start = _selectedModel.transform.InverseTransformPoint(meshFilter.transform.TransformPoint(vertices[startIndex]));
                    Vector3 end = _selectedModel.transform.InverseTransformPoint(meshFilter.transform.TransformPoint(vertices[endIndex]));
                    _edges.Add(new Edge
                    {
                        start = start,
                        end = end
                    });

                }
            }
        }

        private void AddEdge(Dictionary<(int, int), List<Vector3>> edgeNormals, int vertexA, int vertexB, Vector3 normal)
        {
            var key = vertexA < vertexB ? (vertexA, vertexB) : (vertexB, vertexA);
            if (!edgeNormals.TryGetValue(key, out List<Vector3> normals))
            {
                normals = new List<Vector3>();
                edgeNormals.Add(key, normals);
            }
            normals.Add(normal);
        }


        private Vector3 GetEdgeSnappedPoint(Vector2 screenCursorPosition, Vector3 fallbackPoint, out bool snappedToEdge)
        {
            var bestPoint = fallbackPoint;
            var bestDistanceSquared = EdgeSnapRadiusPixels * EdgeSnapRadiusPixels;
            snappedToEdge = false;

            foreach (var edge in _edges)
            {
                var startWorld = _selectedModel.transform.TransformPoint(edge.start);
                var endWorld = _selectedModel.transform.TransformPoint(edge.end);
                var startScreen = _camera.WorldToScreenPoint(startWorld);
                var endScreen = _camera.WorldToScreenPoint(endWorld);

                if (startScreen.z <= 0f || endScreen.z <= 0f)
                {
                    continue;
                }

                var screenStart = new Vector2(startScreen.x, startScreen.y);
                var screenEnd = new Vector2(endScreen.x, endScreen.y);
                var screenSegment = screenEnd - screenStart;
                var segmentLengthSquared = screenSegment.sqrMagnitude;

                if (segmentLengthSquared <= Mathf.Epsilon)
                {
                    continue;
                }

                var screenT = Mathf.Clamp01(Vector2.Dot(screenCursorPosition - screenStart, screenSegment) / segmentLengthSquared);

                var closestScreenPoint = screenStart + screenSegment * screenT;
                var screenDelta = closestScreenPoint - screenCursorPosition;
                var distanceSquared = screenDelta.sqrMagnitude;

                if (distanceSquared < bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    snappedToEdge = true;

                    var edgeT = screenT * startScreen.z /(endScreen.z * (1f - screenT) + startScreen.z * screenT);
                    var edgeDirection = endWorld - startWorld;
                    bestPoint = startWorld + edgeDirection * edgeT;
                }
            }

            return bestPoint;
        }

        private Vector3 GetSnappedPoint(Vector2 screenPosition, RaycastHit hitSurface, out MeasurementSnapType snapType)
        {
            var edgePoint = GetEdgeSnappedPoint(screenPosition, hitSurface.point, out var snappedToEdge);
            var snappedPoint = GetCornerSnappedPoint(screenPosition, edgePoint, out var snappedToCorner);

            if (snappedToCorner)
            {
                snapType = MeasurementSnapType.Corner;
            }
            else if (snappedToEdge)
            {
                snapType = MeasurementSnapType.Edge;
            }
            else
            {
                snapType = MeasurementSnapType.Surface;
            }

            return snappedPoint;
        }


    }

}