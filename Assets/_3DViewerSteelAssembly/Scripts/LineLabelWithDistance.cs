using TMPro;
using UnityEngine;

namespace ThreeDViewerSteelAssembly
{
    public class LineLabelWithDistance : MonoBehaviour
    {
        [SerializeField] private GameObject _point1;
        [SerializeField] private GameObject _point2;
        [SerializeField] private LineRenderer _line;
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private Transform _labelRoot;

        internal void Init(Vector3 position1, Vector3 position2, string distance)
        {
            _point1.transform.position = position1;
            _point2.transform.position = position2;
            _label.text = $"{distance} mm";
            _labelRoot.position = (position1 + position2) / 2;
            _line.SetPosition(0, _line.transform.InverseTransformPoint(position1));
            _line.SetPosition(1, _line.transform.InverseTransformPoint(position2));
        }
    }

}