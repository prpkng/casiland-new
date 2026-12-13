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

        public List<SerializableListHolder<int>> computedShapeIndices = new();


        private void OnValidate() { ComputeShapeIndices(); }

        public void ComputeShapeIndices()
        {
            computedShapeIndices.Clear();

            var allOffsets = new List<Vector2Int[]>();

            for (int i = 0; i < roomCells.Length; i++)
            {
                allOffsets.Add(roomCells
                    .Where((t, j) => i != j)
                    .Select(t => t - roomCells[i]).ToArray());
            }
            
            computedShapeIndices = allOffsets
                .Select(l => new SerializableListHolder<int>(
                    l.Select(v => v.x - v.y * 10)
                        .ToList()
                    )
                ).ToList();
            
        } 
    }
}