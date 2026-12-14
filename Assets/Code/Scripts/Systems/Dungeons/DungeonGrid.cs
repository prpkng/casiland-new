using UnityEngine;

namespace Systems.Dungeons
{
    
    [System.Serializable]
    public class DungeonGrid
    {
        public const int GridSize = 16;
        public const int GridSizeSqr = GridSize*GridSize;

        [SerializeField]
        private int[] gridData = new int[GridSizeSqr];

        public DungeonGrid()
        {
            for (int i = 0; i < GridSizeSqr; i++) gridData[i] = -1;
        }

        public static int ToIndex(Vector2Int pos) => pos.x + pos.y * GridSize;
        public static int ToIndex(int x, int y) => x + y * GridSize;
        public static Vector2Int ToPos(int index) => new(index % GridSize, index / GridSize);

        public bool Has(Vector2Int pos) => Get(pos.x, pos.y) != -1;
        public bool Has(int x, int y) => Get(x, y) != -1;
        public bool Has(int index) => Get(index) != -1;
        
        public int Hasi(Vector2Int pos) => Has(pos.x, pos.y) ? 1 : 0;
        public int Hasi(int x, int y) => Has(x, y) ? 1 : 0;
        public int Hasi(int index) => Has(index) ? 1 : 0;
        
        public int Get(int x, int y) => gridData[y * GridSize + x];
        public int Get(Vector2Int pos) => gridData[pos.y * GridSize + pos.x];
        public int Get(int index) => gridData[index];
        
        public void Set(Vector2Int pos, int value) { gridData[pos.y * GridSize + pos.x] = value; }
        public void Set(int x, int y, int value) { gridData[y * GridSize + x] = value; }
        public void Set(int index, int value) { gridData[index] = value; }
        
        public int this[int index]
        {
            get => Get(index);
            set => Set(index, value);
        }
        
        public int this[int x, int y]
        {
            get => Get(x, y);
            set => Set(x, y, value);
        }
        public int this[Vector2Int pos]
        {
            get => Get(pos.x, pos.y);
            set => Set(pos.x, pos.y, value);
        }
    }
}