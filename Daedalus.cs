using TMPro;

using UnityEngine;
using UnityEngine.InputSystem;

public class Daedalus : MonoBehaviour {
    [Header("Settings")]
    [SerializeField] private GameObject inventory;
    [SerializeField] private GameObject playerStats;
    [SerializeField] private GameObject trainingPanel;
    [SerializeField] private TMP_Text pauseText;
    [SerializeField] private InputActionAsset actionAsset;

    private InputAction _inventoryOpen, _characterSheetOpen;
    
    private bool _isInventoryOpened;
    private bool _isCharacterSheetOpened;
    
    private void Start() {
        _inventoryOpen = actionAsset.FindAction("OpenInventory");
        _characterSheetOpen = actionAsset.FindAction("OpenCharacterSheet");
        _inventoryOpen.performed += OnInventoryOpen;
        _characterSheetOpen.performed += OnCharacterSheetOpen;
    }

    private void OnDisable() {
        _inventoryOpen.performed -= OnInventoryOpen;
        _characterSheetOpen.performed -= OnCharacterSheetOpen;
    }
    
    private void OnInventoryOpen(InputAction.CallbackContext ctx) {
        if (!_isInventoryOpened) {
            _isInventoryOpened = true;
            inventory.SetActive(true);
            inventory.gameObject.SetActive(true);
            pauseText.gameObject.SetActive(true);
            _characterSheetOpen.Disable();
            SetPause();
        }
        else {
            _isInventoryOpened = false;
            inventory.SetActive(false);
            inventory.gameObject.SetActive(false);
            pauseText.gameObject.SetActive(false);
            _characterSheetOpen.Enable();
            ReleasePause();
        }
    }
    
    private void OnCharacterSheetOpen(InputAction.CallbackContext ctx) {
        if (!_isCharacterSheetOpened) {
            _isCharacterSheetOpened = true;
            playerStats.SetActive(true);
            pauseText.gameObject.SetActive(true);
            _inventoryOpen.Disable();
            SetPause();
        }
        else {
            _isCharacterSheetOpened = false;
            playerStats.SetActive(false);
            pauseText.gameObject.SetActive(false);
            _inventoryOpen.Enable();
            ReleasePause();
        }
    }
    
    public void SetPause() {
        Time.timeScale = 0F;
        actionAsset.FindAction("Look").Disable();
        actionAsset.FindAction("Move").Disable();
        actionAsset.FindAction("Attack").Disable();
    }
    
    public void ReleasePause() {
        Time.timeScale = 1F;
        actionAsset.FindAction("Look").Enable();
        actionAsset.FindAction("Move").Enable();
        actionAsset.FindAction("Attack").Enable();
    }
}