using UnityEngine;

public class CursorLock : MonoBehaviour {
    [SerializeField] private bool isCursorLocked = true;

    private void Start() {
        ChangeCursorState();
    }

    private void OnEscape() {
        isCursorLocked = !isCursorLocked;
        ChangeCursorState();
    }
    
    private void ChangeCursorState() {
        if (isCursorLocked) {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}