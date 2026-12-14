using System;
using System.Collections.Generic;
using System.Linq;
using Systems.Dungeons;
using UnityEngine;
using UnityEngine.InputSystem;
using Util;
using Vertx.Debugging;
using Random = UnityEngine.Random;

namespace Code.Scripts.Systems.Dungeons
{
    public class DungeonMapGenerator : MonoBehaviour
    {
        [SerializeField] private float largeRoomCreationChance = 0.3f;
        [SerializeField] private int minRooms = 7;
        [SerializeField] private int maxRooms = 15;
        [SerializeField] private int seed;

        public DungeonPlan dungeonPlan = new();
        private Unity.Mathematics.Random _rng;
        private int _floorPlanCount;
        private int _bossRoomIndex;
        private int _shopRoomIndex;
        private int _itemRoomIndex;

        [SerializeField] private LargeRoomShape[] largeRoomShapes;

        [SerializeField] private float cellSize = 1f;

        private readonly Queue<Vector2Int> _randomWalkQueue = new();
        private List<int> _endRooms = new();
        private List<int> _largeRoomIndices = new();

        public event Action GenerationStarted;
        public event Action<DungeonPlan> GenerationFinished;

        private void Start() { StartGeneration(); }

        private void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                seed = Random.Range(0, 100000);
                StartGeneration();
            }
            if (Keyboard.current.rKey.wasPressedThisFrame)
                StartGeneration();
        }


        public void StartGeneration()
        {
            GenerationStarted?.Invoke();
            _rng = new((uint)seed);
            SetupDungeon();
            GenerationFinished?.Invoke(dungeonPlan);
        }


        private void SetupDungeon()
        {
            dungeonPlan = new();

            _endRooms.Clear();
            _randomWalkQueue.Clear();
            _largeRoomIndices.Clear();


            _floorPlanCount = 0;

            VisitCell(new (5, 4));

            GenerateDungeon();
        }

        private void GenerateDungeon()
        {
            // Random walk algorithm
            while (_randomWalkQueue.Count > 0)
            {
                var pos = _randomWalkQueue.Dequeue();
                var room = dungeonPlan.rooms[dungeonPlan.occupancyGrid[pos.x, pos.y]];

                bool created = false;

                if (pos.x > 1) created |= VisitCell(pos + Vector2Int.left);
                if (pos.x < 9) created |= VisitCell(pos + Vector2Int.right);
                if (pos.y > 2) created |= VisitCell(pos + Vector2Int.down);
                if (pos.y < 7) created |= VisitCell(pos + Vector2Int.up);

                if (created) continue;
                
                room.isEndRoom = true;
                _endRooms.Add(DungeonGrid.ToIndex(pos));
            }

            if (_floorPlanCount < minRooms)
            {
                SetupDungeon();
                return;
            }

            CleanEndRoomsList();

            SetupSpecialRooms();
        }

        private void CleanEndRoomsList() =>
            _endRooms.RemoveAll(item => _largeRoomIndices.Contains(item) || GetNeighborCount(item) > 1);

        private void SetupSpecialRooms()
        {
            _bossRoomIndex = _endRooms.Count > 0 ? _endRooms[^1] : -1;
            if (_bossRoomIndex != -1)
                _endRooms.RemoveAt(_endRooms.Count - 1);

            _shopRoomIndex = PickRandomEndRoom();
            _itemRoomIndex = PickRandomEndRoom();

            if (_itemRoomIndex == -1 || _shopRoomIndex == -1 || _bossRoomIndex == -1)
            {
                SetupDungeon();
                return;
            }

            dungeonPlan.rooms[dungeonPlan.occupancyGrid[_bossRoomIndex]].roomType = RoomType.Boss;
            dungeonPlan.rooms[dungeonPlan.occupancyGrid[_shopRoomIndex]].roomType = RoomType.Shop;
            dungeonPlan.rooms[dungeonPlan.occupancyGrid[_itemRoomIndex]].roomType = RoomType.Item;
        }

        private int PickRandomEndRoom()
        {
            if (_endRooms.Count == 0) return -1;
            int index = _rng.NextInt(0, _endRooms.Count);
            int room = _endRooms[index];
            _endRooms.RemoveAt(index);
            return room;
        }

        private int GetNeighborCount(int index)
        {
            var grid = dungeonPlan.occupancyGrid;
            return grid.Hasi(index - 10)
                + grid.Hasi(index - 1)
                + grid.Hasi(index + 10)
                + grid.Hasi(index + 1);
        }

        private int GetNeighborCount(Vector2Int pos)
        {
            var grid = dungeonPlan.occupancyGrid;
            return grid.Hasi(pos + Vector2Int.down)
                   + grid.Hasi(pos + Vector2Int.left)
                   + grid.Hasi(pos + Vector2Int.up)
                   + grid.Hasi(pos + Vector2Int.right);
        }

        private bool VisitCell(Vector2Int cell)
        {
            if (dungeonPlan.occupancyGrid[cell] != -1 || GetNeighborCount(cell) > 1 || _floorPlanCount > maxRooms ||
                _rng.NextFloat() < 0.5f)
                return false;

            // Try to create a large room if beyond random threshold
            if (_rng.NextFloat() < largeRoomCreationChance
                && cell.x != 5 && cell.y != 4 // Not center cell
                && TryCreateLargeRoom(cell)) 
                return true;

            _randomWalkQueue.Enqueue(cell);
            AddRoomPlan(cell);

            return true;
        }

        private bool TryCreateLargeRoom(Vector2Int pos)
        {
            foreach (var shape in largeRoomShapes
                         .OrderBy(_ =>
                             _rng.NextFloat())) // shuffle the list so we don't spawn the same rooms every time
            {
                for (int i = 0; i < shape.computedShapeOffsets.Count; i++)
                {
                    if (TryPlaceLargeRoom(pos, shape, i))
                        return true;
                }
            }

            return false;
        }

        private bool TryPlaceLargeRoom(Vector2Int origin, LargeRoomShape roomShape, int variationIndex)
        {
            var offsets = roomShape.computedShapeOffsets[variationIndex].list;
            var currentRoomPositions = new List<Vector2Int>() { origin };
            foreach (var offset in offsets)
            {
                var currentCheckingPos = origin + offset;

                if (currentCheckingPos.x is < 0 or >= DungeonGrid.GridSize)
                    return false;
                if (currentCheckingPos.y is < 1 or > DungeonGrid.GridSize)
                    return false;
                if (dungeonPlan.occupancyGrid[currentCheckingPos.x, currentCheckingPos.y] != -1)
                    return false;

                if (currentCheckingPos == origin) continue;
                if (currentCheckingPos.x == 0) continue;

                currentRoomPositions.Add(currentCheckingPos);
            }

            if (currentRoomPositions.Count == 1) return false;
            if (currentRoomPositions.Count != roomShape.roomCells.Length) return false;

            foreach (var pos in currentRoomPositions)
                _randomWalkQueue.Enqueue(pos);
            
            var indices = currentRoomPositions.Select(DungeonGrid.ToIndex).ToArray();
            foreach (int index in indices)
            {
                _largeRoomIndices.Add(index);
            }

            var plan = AddRoomPlan(currentRoomPositions.ToArray());
            plan.isLargeRoom = true;
            plan.alternativeRoomShape = roomShape;
            return true;
        }


        private RoomPlan AddRoomPlan(params Vector2Int[] roomCells)
        {
            _floorPlanCount += roomCells.Length;
            var plan = new RoomPlan();
            int count = dungeonPlan.rooms.Count;
            foreach (var pos in roomCells)
                dungeonPlan.occupancyGrid[pos.x, pos.y] = count;
            dungeonPlan.rooms.Add(plan);
            
            
            var positions = roomCells.OrderBy(DungeonGrid.ToIndex).ToArray();
            plan.roomPosition = positions[0];
            plan.roomCells = positions;
            
            
            return plan;
        }
    }
}