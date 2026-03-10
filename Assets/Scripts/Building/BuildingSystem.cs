using System.Collections.Generic;
using TaigaSurvival.Inventory;
using UnityEngine;

namespace TaigaSurvival.Building
{
    public class BuildingSystem : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private InventorySystem inventory;
        [SerializeField] private LayerMask buildMask;
        [SerializeField] private List<BuildPieceData> buildPieces = new();

        private BuildPieceData selectedPiece;

        public void SelectPiece(BuildPieceData piece) => selectedPiece = piece;

        public bool TryPlaceSelected()
        {
            if (selectedPiece == null || playerCamera == null)
            {
                return false;
            }

            if (!inventory.HasItems(selectedPiece.requiredItem, selectedPiece.requiredAmount))
            {
                return false;
            }

            Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f));
            if (!Physics.Raycast(ray, out RaycastHit hit, 6f, buildMask))
            {
                return false;
            }

            Vector3 placePos = hit.point;
            if (selectedPiece.needsGroundSnap)
            {
                placePos.y = hit.point.y;
            }

            Instantiate(selectedPiece.prefab, placePos, Quaternion.identity);
            inventory.Remove(selectedPiece.requiredItem, selectedPiece.requiredAmount);
            return true;
        }
    }
}
