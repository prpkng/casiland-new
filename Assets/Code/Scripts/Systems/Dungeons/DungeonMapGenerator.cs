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

        private readonly Queue<int> _cellQueue = new();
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
            _cellQueue.Clear();
            _largeRoomIndices.Clear();


            _floorPlanCount = 0;

            VisitCell(45);

            GenerateDungeon();
        }

        private void GenerateDungeon()
        {
            // Random walk algorithm
            while (_cellQueue.Count > 0)
            {
                int index = _cellQueue.Dequeue();
                int x = index % 10;
                var room = dungeonPlan.rooms[dungeonPlan.occupancyGrid[index]];

                bool created = false;

                if (x > 1) created |= VisitCell(index - 1);
                if (x < 9) created |= VisitCell(index + 1);
                if (index > 20) created |= VisitCell(index - 10);
                if (index < 70) created |= VisitCell(index + 10);

                if (!created)
                {
                    room.isEndRoom = true;
                    _endRooms.Add(index);
                }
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

        private bool VisitCell(int index)
        {
            if (dungeonPlan.occupancyGrid[index] != -1 || GetNeighborCount(index) > 1 || _floorPlanCount > maxRooms ||
                _rng.NextFloat() < 0.5f)
                return false;

            // Try to create a large room if beyond random threshold
            if (_rng.NextFloat() < largeRoomCreationChance
                && index != 45
                && TryCreateLargeRoom(index)) // Not centered
                return true;

            _cellQueue.Enqueue(index);
            AddRoomPlan(index);

            return true;
        }

        private bool TryCreateLargeRoom(int index)
        {
            foreach (var shape in largeRoomShapes
                         .OrderBy(_ =>
                             _rng.NextFloat())) // shuffle the list so we don't spawn the same rooms every time
            {
                for (int i = 0; i < shape.computedShapeIndices.Count; i++)
                {
                    if (TryPlaceLargeRoom(index, shape, i))
                        return true;
                }
            }

            return false;
        }

        private bool TryPlaceLargeRoom(int origin, LargeRoomShape roomShape, int variationIndex)
        {
            var offsets = roomShape.computedShapeIndices[variationIndex].list;
            var currentRoomIndices = new List<int>() { origin };
            foreach (int offset in offsets)
            {
                int currentCheckingIndex = origin + offset;

                if (currentCheckingIndex < 10 || currentCheckingIndex + 10 >= DungeonGrid.GridSizeSqr)
                    return false;
                if (dungeonPlan.occupancyGrid[currentCheckingIndex] != -1)
                    return false;

                if (currentCheckingIndex == origin) continue;
                if (currentCheckingIndex % 10 == 0) continue;

                currentRoomIndices.Add(currentCheckingIndex);
            }

            if (currentRoomIndices.Count == 1) return false;
            if (currentRoomIndices.Count != roomShape.roomCells.Length) return false;

            foreach (int index in currentRoomIndices)
            {
                _cellQueue.Enqueue(index);
                _largeRoomIndices.Add(index);
            }

            var plan = AddRoomPlan(currentRoomIndices.ToArray());
            plan.isLargeRoom = true;
            plan.alternativeRoomShape = roomShape;
            return true;
        }


        private RoomPlan AddRoomPlan(params int[] roomIndices)
        {
            _floorPlanCount += roomIndices.Length;
            var plan = new RoomPlan();
            int count = dungeonPlan.rooms.Count;
            foreach (int index in roomIndices)
                dungeonPlan.occupancyGrid[index] = count;
            dungeonPlan.rooms.Add(plan);
            
            
            var positions = roomIndices.OrderBy(i => i).Select(index => new Vector2Int(index % 10, index / 10)).ToArray();
            plan.roomPosition = positions[0];
            plan.roomCells = positions;
            
            
            return plan;
        }
    }
}