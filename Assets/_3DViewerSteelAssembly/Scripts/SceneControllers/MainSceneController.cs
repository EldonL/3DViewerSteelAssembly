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
        private ActiveModelNavigation _activeModelNavigation = ActiveModelNavigation.None;
        private Vector2 _lastMousePos;
        private Vector3 _cameraStartTransform; 

        protected override void Start()
        {
            base.Start();
            _mainView = ShowView(ViewType.mainView) as MainView;
            _mainView.HideMeasureBar();
            _cameraStartTransform = _camera.transform.position;
        }
        
        private void Update()
        {
            Move();
            Rotate();
            Zoom();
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
                return;
            }
        }

        private void Zoom()
        {
            var mouse = Mouse.current;

            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Approximately(scroll, 0f))
            {
                return;
            }

            _camera.transform.position += _camera.transform.forward * scroll * _zoomSpeed;

        }
        
        public void OnResetPressed()
        {
            _camera.transform.position = _cameraStartTransform;
        }
    }

}