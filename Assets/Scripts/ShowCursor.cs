using StarterAssets;
using UnityEngine;

public class ShowCursor : MonoBehaviour
{
    [Header("Player Controls")]
    [SerializeField] FirstPersonController playerController;
    [SerializeField] MonoBehaviour cameraRotationController;

    public void ShowMouse()
    {
        // Stop player movement
        if (playerController != null)
            playerController.enabled = false;

        // Stop camera rotation
        if (cameraRotationController != null)
            cameraRotationController.enabled = false;

        // Unlock and show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void HideMouse()
    {
        // Restore player movement
        if (playerController != null)
            playerController.enabled = true;

        // Restore camera rotation
        if (cameraRotationController != null)
            cameraRotationController.enabled = true;

        // Lock and hide cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}