using Code.Scripts.Systems.Dungeons;
using UnityEngine;

namespace Systems.Dungeons
{
    [System.Serializable]
    public class RoomPlan
    {
        public RoomType roomType = RoomType.Normal;
        public bool isLargeRoom;
        public bool isEndRoom;
        /// Null if <see cref="isLargeRoom"/> is false
        public LargeRoomShape alternativeRoomShape;

        public Vector2Int roomPosition;
        public Vector2Int[] roomCells;


    }
}