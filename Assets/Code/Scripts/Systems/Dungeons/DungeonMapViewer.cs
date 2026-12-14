using System;
using System.Collections.Generic;
using System.Linq;
using Code.Scripts.Systems.Dungeons;
using UnityEngine;

namespace Systems.Dungeons
{
    public class DungeonMapViewer : MonoBehaviour
    {
        [SerializeField] private DungeonMapGenerator mapGenerator;
        [Space]
        [SerializeField] private float cellSize = 1f;
        [SerializeField] private GameObject cellPrefab;
        
        [Header("Special Room Icons")] 
        
        [SerializeField] private Sprite bossRoomSprite;
        [SerializeField] private Sprite shopRoomSprite;
        [SerializeField] private Sprite itemRoomSprite;


        private readonly List<Cell> _spawnedCells = new();

        private void Awake() { mapGenerator.GenerationFinished += OnGenerationFinished; }

        private void OnGenerationFinished(DungeonPlan plan)
        {
            foreach (var cell in _spawnedCells) Destroy(cell.gameObject);
            _spawnedCells.Clear();
            foreach (var room in plan.rooms)
                SpawnRoom(room);
            
        }

        private void SpawnRoom(RoomPlan room)
        {
            var pos = new Vector2(room.roomPosition.x * cellSize, -room.roomPosition.y * cellSize);
            var newCell = Instantiate(cellPrefab, transform).GetComponent<Cell>();
            newCell.roomPlan = room;
            if (room.roomType != RoomType.Normal)
                newCell.SetSpecialRoomIcon(room.roomType switch
                {
                    RoomType.Boss => bossRoomSprite,
                    RoomType.Shop => shopRoomSprite,
                    RoomType.Item => itemRoomSprite,
                    _ => throw new ArgumentOutOfRangeException()
                });

            if (room.isLargeRoom)
            {
                pos = GetRoomCenter(room);
                newCell.SetCellSprite(room.alternativeRoomShape.roomSprite);
                newCell.ApplyRotation(room.alternativeRoomShape.roomSpriteRotation);
            }

            newCell.transform.position = pos;
            
            _spawnedCells.Add(newCell);
        }

        private Vector2 GetRoomCenter(RoomPlan room)
        {
            var center = room.roomCells.Aggregate(Vector2.zero, (acc, v) => acc + v) / room.roomCells.Length * cellSize;
            center.x = Mathf.Round(center.x * 2f) / 2f;
            center.y = -Mathf.Round(center.y * 2f) / 2f;
            return center;
        }
    }
}