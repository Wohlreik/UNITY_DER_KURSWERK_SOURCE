using System.Collections.Generic;

using TMPro;

using UnityEngine;
using UnityEngine.UI;

namespace UI {
    public class InventoryBehaviour : MonoBehaviour {
        [Header("Settings")]
        [SerializeField] private List<Image> icons = new();
        [SerializeField] private List<TMP_Text> amounts = new();

        [Header("References")]
        [SerializeField] private Classes.Inventory.Inventory inventory;
        [SerializeField] private ItemContextMenu itemsMenu;
        
        public void UpdateInventoryContents() {
            for (int idx = 0; idx < inventory.GetSize(); ++idx) {
                icons[idx].color = new Color(1F, 1F, 1F, 1F);
                icons[idx].sprite = inventory.GetItem(idx).instance.icon;
                amounts[idx].text = inventory.GetAmount(idx) > 1 ? inventory.GetAmount(idx).ToString() : string.Empty;
            }
            for (int idx = inventory.GetSize(); idx < icons.Count; ++idx) {
                icons[idx].color = new Color(1F, 1F, 1F, 0F);
                icons[idx].sprite = null;
                amounts[idx].text = string.Empty;
            }
        }

        public void ShowContextMenu(int ithSlot) {
            if (inventory.GetItem(ithSlot) != null) {
                itemsMenu.Show(icons[ithSlot].transform, ithSlot);
            }
        }
    }
}