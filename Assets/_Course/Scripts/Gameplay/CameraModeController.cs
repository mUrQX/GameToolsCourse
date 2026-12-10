using UnityEngine;
using UnityEngine.InputSystem;
public class CameraModeController : MonoBehaviour
{
    public Behaviour followCamera, overviewCamera;
    private bool overview;
    public void OnToggleCamera(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        overview = !overview;
        followCamera.enabled = !overview;
        overviewCamera.enabled = overview;
        Debug.Log(overview ? "CM_Overview" : "CM_Follow");
    }
}
