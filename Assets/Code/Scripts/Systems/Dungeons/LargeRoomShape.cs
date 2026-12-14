using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Util;

[Serializable]
public class SerializableListHolder<T>
{
    [SerializeField] public List<T> list;
    
    public SerializableListHolder(List<T> list)
    {
        this.list = list;
    }
}

namespace Code.Scripts.Systems.Dungeons
{
    [CreateAssetMenu(fileName = "CustomRoomShape", menuName = "Casiland/DungeonGenerator/LargeRoomShape", order = 0)]
    public class LargeRoomShape : ScriptableObject
    {
        public Vector2Int[] roomCells;
        public Sprite roomSprite;
        public float roomSpriteRotation = 0f;

        public List<SerializableListHolder<Vector2Int>> computedShapeOffsets = new();


        private void OnValidate() { ComputeShapeIndices(); }

        public void ComputeShapeIndices()
        {
            var allOffsets = new List<Vector2Int[]>();

            for (int i = 0; i < roomCells.Length; i++)
            {
                allOffsets.Add(roomCells
                    .Where((t, j) => i != j)
                    .Select(t => t - roomCells[i]).ToArray());
            } 
            
            computedShapeOffsets = allOffsets
                .Select(l => new SerializableListHolder<Vector2Int>(l.Select(v => new Vector2Int(v.x, -v.y)).ToList())).ToList();
            
        } 
    }
}