using System.Globalization;
using UnityEngine;
using ThreeDViewerSteelAssembly.UIs.Menus.Views;
using UnityEngine.InputSystem;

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
            if(_confirmView !=null)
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
                return;
            }

            var mouse = Mouse.current;
            var screenPosition = mouse.position.ReadValue();
            if (mouse.leftButton.wasPressedThisFrame)
            {
                _isMeasuringDrag = TryGetSelectedModelHit(screenPosition, out var firstHit);
                _hasMeasurementDragMoved = false;
                _measurementDragStartPosition = screenPosition;
                if (_isMeasuringDrag)
                {
                    _firstMeasurementPointLocal = _selectedModel.transform.InverseTransformPoint(firstHit.point);
                }
            }

            if (_isMeasuringDrag &&
                mouse.leftButton.isPressed &&
                (screenPosition - _measurementDragStartPosition).sqrMagnitude >=
                MeasurementDragThreshold * MeasurementDragThreshold)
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
            if (!TryGetSelectedModelHit(screenPosition, out var hit))
            {
                return;
            }

            var firstMeasurementPoint = _selectedModel.transform.TransformPoint(_firstMeasurementPointLocal);
            var secondMeasurementPoint = hit.point;
            var distanceInMillimeters = Mathf.RoundToInt(Vector3.Distance(firstMeasurementPoint, secondMeasurementPoint) * 1000f);
            var measurement = Instantiate(_lineLabelWithDistancePrefab, _selectedModel.transform);
            var measurementPosition = (firstMeasurementPoint + secondMeasurementPoint) * 0.5f;
            measurement.transform.position = measurementPosition;
            measurement.transform.rotation = Quaternion.LookRotation(measurementPosition - _camera.transform.position, _camera.transform.up);
            measurement.Init(firstMeasurementPoint, secondMeasurementPoint, distanceInMillimeters.ToString());

        }

        private bool TryGetSelectedModelHit(Vector2 screenPosition, out RaycastHit selectedModelHit)
        {
            if (!Physics.Raycast(_camera.ScreenPointToRay(screenPosition), out selectedModelHit))
            {
                return false;
            }

            return selectedModelHit.transform == selectedModelHit.transform.IsChildOf(_selectedModel.transform);
        }

    }

}