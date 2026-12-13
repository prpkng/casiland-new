using System.Collections.Generic;

namespace Systems.Dungeons
{
    [System.Serializable]
    public class DungeonPlan
    {
        public DungeonGrid occupancyGrid = new();
        public List<RoomPlan> rooms = new List<RoomPlan>();
    }
}