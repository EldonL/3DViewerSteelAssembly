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
        [SerializeField] private Camera _camera;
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
        private readonly RaycastHit[] _pivotRaycastHits = new RaycastHit[64];
        private bool _isRotatingDrag;

        protected override void Start()
        {
            base.Start();
            _mainView = ShowView(ViewType.mainView) as MainView;
            _mainView.HideMeasureBar();
            _cameraStartPosition = _camera.transform.position;
            _selectedModelStartPosition = _selectedModel.transform.position;
            _selectedModelStartRotation = _selectedModel.transform.rotation;
            _pivotStartPosition = GetSelectedModelBounds().center;
            _pivot.transform.position = _pivotStartPosition;
            _pivot.SetActive(false);
            Top();
        }
        
        private void Update()
        {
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
        }
        private void Move()
        {
            if (_activeModelNavigation != ActiveModelNavigation.Move)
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
        }

        private void Rotate()
        {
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

            var delta = currentMousePos - _lastMousePos;
            RotateObjectAroundCurrentPivot(Vector3.up, delta.x * _rotationSpeed);
            RotateObjectAroundCurrentPivot(Vector3.right, -delta.y * _rotationSpeed);
            _lastMousePos = currentMousePos;
        }

        private Bounds GetSelectedModelBounds()
        {
            var renderers = _selectedModel.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                Debug.LogError("The selected model has no renderers; its pivot cannot be initialized from its bounds.", _selectedModel);
                return new Bounds(_selectedModel.transform.position, Vector3.zero);
            }

            var bounds = renderers[0].bounds;
            for (var i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            return bounds;
        }

        private void UpdatePivotFromViewCenter()
        {
            Physics.SyncTransforms();
            var centerRay = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            var hitCount = Physics.RaycastNonAlloc(centerRay, _pivotRaycastHits, _camera.farClipPlane);
            var closestDistance = float.PositiveInfinity;
            var foundModelHit = false;
            var closestHit = default(RaycastHit);

            for (var i = 0; i < hitCount; i++)
            {
                var hit = _pivotRaycastHits[i];
                var hitTransform = hit.collider.transform;
                if (hitTransform != _selectedModel.transform && !hitTransform.IsChildOf(_selectedModel.transform))
                {
                    continue;
                }

                if (hit.distance < closestDistance)
                {
                    closestDistance = hit.distance;
                    closestHit = hit;
                    foundModelHit = true;
                }
            }

            if (foundModelHit)
            {
                _pivot.transform.position = closestHit.point;
            }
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
            _isRotatingDrag = false;
            _pivot.SetActive(false);
            Top();
        }

        private void ResetToStartPositionAndRotationZero()
        {
            _camera.transform.position = _cameraStartPosition;
            _pivot.transform.position = _pivotStartPosition;
            _selectedModel.transform.position = _selectedModelStartPosition;
            _selectedModel.transform.rotation = Quaternion.identity;
        }
        

    }

}