
using UnityEngine;
using UnityEngine.UI;

namespace ThreeDViewerSteelAssembly
{
    public class MarkerFollowsPointer : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private SpriteRenderer _spriteRenderer; 
        [SerializeField] private Sprite _cornerIcon;
        [SerializeField] private Sprite _edgeIcon;
        [SerializeField] private Sprite _surfaceIcon;

        internal void EnableMarkerFollowsPointer(bool isEnable)
        {
            _root.SetActive(isEnable);
        }

        internal void SetCornerIcon()
        {
           _spriteRenderer.sprite = _cornerIcon;
        }

        internal void SetEdgeIcon()
        {
            _spriteRenderer.sprite = _edgeIcon;
        }
        
        internal void SetSurfaceIcon()
        {
            _spriteRenderer.sprite = _surfaceIcon;
        }
        
        
    }

}