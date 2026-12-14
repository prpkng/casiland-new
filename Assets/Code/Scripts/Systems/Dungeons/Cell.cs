using System.Collections.Generic;
using Systems.Dungeons;
using UnityEngine;

namespace Code.Scripts.Systems.Dungeons
{
    public class Cell : MonoBehaviour
    {
        public RoomPlan roomPlan;
        public LargeRoomShape customRoomShape;
        
        [SerializeField] private SpriteRenderer iconRenderer;
        [SerializeField] private SpriteRenderer cellRenderer;

        public void SetSpecialRoomIcon(Sprite icon) => iconRenderer.sprite = icon;
        public void SetCellSprite(Sprite sprite) => cellRenderer.sprite = sprite;

        // Special method to rotate L-shaped rooms
        // This assumes that the 0° starting rotation is "L"
        public void RotateCell(List<int> connectedCells)
        {
            // Sort the connections so that we start at the top-left-most
            connectedCells.Sort();
            int index = connectedCells[0];
            
            // ⌈-shaped room, +1 means right and +10 means down
            if (connectedCells.Contains(index + 1) && connectedCells.Contains(index + 10))
                ApplyRotation(-90f);
            // ⌉-shaped room, +1 means right and +11 means down+right
            if (connectedCells.Contains(index + 1) && connectedCells.Contains(index + 11))
                ApplyRotation(180f);
            // ⌋-shaped room, odd case, since we start at the top-right. 
            // in that case, we need +10 to go down and -1 to go left, so +9. and +10 just goes down as usual
            if (connectedCells.Contains(index + 9) && connectedCells.Contains(index + 10))
                ApplyRotation(90f);
            
        }
        
        public void ApplyRotation(float angle) => transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
