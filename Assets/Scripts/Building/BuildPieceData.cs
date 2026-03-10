using TaigaSurvival.Inventory;
using UnityEngine;

namespace TaigaSurvival.Building
{
    [CreateAssetMenu(menuName = "Taiga/Building/Piece")]
    public class BuildPieceData : ScriptableObject
    {
        public string pieceId;
        public string displayName;
        public GameObject prefab;
        public ItemData requiredItem;
        public int requiredAmount = 1;
        public bool needsGroundSnap = true;
    }
}
