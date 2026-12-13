using UnityEngine;

namespace Systems.Dungeons
{
    
    [System.Serializable]
    public class DungeonGrid
    {
        public const int GridSize = 10;
        public const int GridSizeSqr = GridSize*GridSize;

        [SerializeField]
        private int[] gridData = new int[GridSizeSqr];

        public DungeonGrid()
        {
            for (int i = 0; i < GridSizeSqr; i++) gridData[i] = -1;
        }

        public bool Has(int x, int y) => Get(x, y) != -1;
        public bool Has(int index) => Get(index) != -1;
        public int Hasi(int x, int y) => Has(x, y) ? 1 : 0;
        public int Hasi(int index) => Has(index) ? 1 : 0;
        public int Get(int index) => gridData[index];
        public int Get(int x, int y) => gridData[y * GridSize + x];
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
    }
}