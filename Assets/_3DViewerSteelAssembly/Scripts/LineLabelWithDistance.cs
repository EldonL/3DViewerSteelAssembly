using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThreeDViewerSteelAssembly
{
    public class LineLabelWithDistance : MonoBehaviour
    {
        [SerializeField] private GameObject _point1;
        [SerializeField] private GameObject _point2;
        [SerializeField] private LineRenderer _line;
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private Transform _labelRoot;
        [SerializeField] private Image _background;
        [SerializeField] private Shader _alwaysOnTopUiShader;
        [SerializeField] private Shader _alwaysOnTopTextShader;
        private float _pointSizePixels = 10f;
        private float _lineWidthPixels = 2f;
        private float _labelHeightPixels = 24f;

        private Camera _camera;
        private Material _backgroundOverlayMaterial;
        private Material _textOverlayMaterial;

        private void Awake()
        {
            _backgroundOverlayMaterial = new Material(_background.material)
            {
                shader = _alwaysOnTopUiShader,
                renderQueue = 4000
            };
            _background.material = _backgroundOverlayMaterial;

            _textOverlayMaterial = new Material(_label.fontSharedMaterial)
            {
                shader = _alwaysOnTopTextShader,
                renderQueue = 4000
            };
            _label.fontSharedMaterial = _textOverlayMaterial;
        }

        internal void Init(Vector3 position1, Vector3 position2, string distance, Camera camera)
        {
            _camera = camera;
            _point1.transform.position = position1;
            _point2.transform.position = position2;
            _label.text = $"{distance} mm";
            _labelRoot.position = (position1 + position2) / 2;
            _line.SetPosition(0, _line.transform.InverseTransformPoint(position1));
            _line.SetPosition(1, _line.transform.InverseTransformPoint(position2));
            UpdateVisualSize();
        }

        private void LateUpdate()
        {
            UpdateVisualSize();
        }
        private void OnDestroy()
        {
            if (_backgroundOverlayMaterial != null)
            {
                Destroy(_backgroundOverlayMaterial);
            }

            if (_textOverlayMaterial != null)
            {
                Destroy(_textOverlayMaterial);
            }
        }

        private void UpdateVisualSize()
        {
            _point1.transform.localScale = Vector3.one * GetWorldSizeForPixels(_point1.transform.position, _pointSizePixels);
            _point2.transform.localScale = Vector3.one * GetWorldSizeForPixels(_point2.transform.position, _pointSizePixels);

            var lineMidpoint = (_point1.transform.position + _point2.transform.position) * 0.5f;
            _line.widthMultiplier = GetWorldSizeForPixels(lineMidpoint, _lineWidthPixels);

            var labelHeightInLocalUnits = _label.rectTransform.rect.height;
            var labelHeightInWorldUnits = GetWorldSizeForPixels(_labelRoot.position, _labelHeightPixels);
            _labelRoot.localScale = Vector3.one * (labelHeightInWorldUnits / labelHeightInLocalUnits);
        }


        private float GetWorldSizeForPixels(Vector3 worldPosition, float sizeInPixels)
        {
            var distance = Vector3.Distance(_camera.transform.position, worldPosition);
            var verticalWorldHeight = 2f * distance * Mathf.Tan(_camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            return verticalWorldHeight * sizeInPixels / Screen.height;
        }
    }

}