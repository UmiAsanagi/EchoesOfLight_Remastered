using UnityEngine;
using UnityEngine.Tilemaps;

namespace Echoes
{
    // Jubin automatik: memilih sprite berdasarkan 8 jiran. Boleh dicat terus dengan Tile Palette.
    [CreateAssetMenu(menuName = "Echoes/Auto Tile")]
    public class AutoTile : TileBase
    {
        public Sprite[] sprites; public int[] index;
        static readonly Vector3Int[] N = { new Vector3Int(0, 1, 0), new Vector3Int(1, 1, 0), new Vector3Int(1, 0, 0), new Vector3Int(1, -1, 0), new Vector3Int(0, -1, 0), new Vector3Int(-1, -1, 0), new Vector3Int(-1, 0, 0), new Vector3Int(-1, 1, 0) };
        public override void RefreshTile(Vector3Int p, ITilemap t) { for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++) t.RefreshTile(p + new Vector3Int(x, y, 0)); }
        public override void GetTileData(Vector3Int p, ITilemap t, ref TileData d)
        {
            int m = 0; for (int i = 0; i < 8; i++) if (t.GetTile(p + N[i]) == this) m |= 1 << i;
            int v = (p.x & 1) + ((p.y & 1) == 0 ? 2 : 0); if (index == null || index.Length < 256 || sprites == null) return;
            d.sprite = sprites[index[m] * 4 + v]; d.color = Color.white; d.colliderType = Tile.ColliderType.Grid; d.flags = TileFlags.LockTransform; d.transform = Matrix4x4.identity;
        }
    }
}
