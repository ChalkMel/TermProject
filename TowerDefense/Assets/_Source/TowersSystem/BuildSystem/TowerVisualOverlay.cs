using UnityEngine;
using UnityEngine.Tilemaps;

namespace TowersSystem.BuildSystem
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class TowerVisualOverlay : MonoBehaviour
    {
        [SerializeField] private Vector3 manualOffset;

        private SpriteRenderer _sr;
        private Tilemap _tilemap;
        private Vector3Int _cell;

        public SpriteRenderer Renderer => _sr;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
        }

        public void Init(Tilemap tilemap, Vector3Int cell)
        {
            _tilemap = tilemap;
            _cell = cell;
            Refresh();
        }
        
        public void Refresh()
        {
            if (_tilemap == null || _sr == null) return;

            if (_tilemap.GetTile(_cell) is not Tile tile || tile.sprite == null)
            {
                _sr.enabled = false;
                return;
            }

            _sr.enabled = true;
            _sr.sprite  = tile.sprite;
            _sr.color   = _tilemap.GetColor(_cell);

            var tmR = _tilemap.GetComponent<TilemapRenderer>();
            if (tmR != null)
            {
                _sr.sortingLayerID = tmR.sortingLayerID;
                _sr.sortingOrder   = tmR.sortingOrder + 1;
            }
            
            Matrix4x4 matrix = _tilemap.GetTransformMatrix(_cell);
            bool flipped = matrix.lossyScale.x < 0f;
            _sr.flipX = flipped;

            
            Vector3 effectiveOffset = flipped
                ? new Vector3(-manualOffset.x, manualOffset.y, manualOffset.z)
                : manualOffset;

            Vector3 cellCenter = _tilemap.GetCellCenterWorld(_cell);
            Vector3 cellSize   = _tilemap.cellSize;
            Vector3 anchorOff  = new Vector3(
                (_tilemap.tileAnchor.x - 0.5f) * cellSize.x,
                (_tilemap.tileAnchor.y - 0.5f) * cellSize.y,
                0f);

            transform.position   = cellCenter + anchorOff + effectiveOffset;
            transform.rotation   = Quaternion.identity;
            transform.localScale = Vector3.one;
        }
    }
}