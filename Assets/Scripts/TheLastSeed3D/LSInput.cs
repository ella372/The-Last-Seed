using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Leximi i tastierës/miut (Input System i ri, me rezervë për Input-in e vjetër)
public static class LSInput
{
#if ENABLE_INPUT_SYSTEM
    static Keyboard K => Keyboard.current;
    static Mouse Ms => Mouse.current;
    static Gamepad Gp => Gamepad.current;

    public static Vector2 Move()
    {
        Vector2 v = Vector2.zero;
        if (K != null)
        {
            if (K.wKey.isPressed || K.upArrowKey.isPressed) v.y += 1;
            if (K.sKey.isPressed || K.downArrowKey.isPressed) v.y -= 1;
            if (K.dKey.isPressed || K.rightArrowKey.isPressed) v.x += 1;
            if (K.aKey.isPressed || K.leftArrowKey.isPressed) v.x -= 1;
        }
        if (Gp != null) v += Gp.leftStick.ReadValue();
        return Vector2.ClampMagnitude(v, 1f);
    }
    public static bool Shoot() => (Ms != null && Ms.leftButton.isPressed) || (K != null && K.jKey.isPressed) || (Gp != null && Gp.rightTrigger.isPressed);
    public static bool Jump() => (K != null && K.spaceKey.wasPressedThisFrame) || (Gp != null && Gp.buttonSouth.wasPressedThisFrame);
    public static bool Dash() => (K != null && (K.leftShiftKey.wasPressedThisFrame || K.kKey.wasPressedThisFrame)) || (Gp != null && Gp.buttonEast.wasPressedThisFrame);
    public static bool Interact() => (K != null && K.eKey.wasPressedThisFrame) || (Gp != null && Gp.buttonWest.wasPressedThisFrame);
    public static bool Bloom() => (K != null && K.qKey.wasPressedThisFrame) || (Gp != null && Gp.buttonNorth.wasPressedThisFrame);
    public static bool Shield() => (K != null && K.fKey.wasPressedThisFrame) || (Gp != null && Gp.leftShoulder.wasPressedThisFrame);
    public static bool Bomb() => (K != null && K.rKey.wasPressedThisFrame) || (Gp != null && Gp.rightShoulder.wasPressedThisFrame);
    public static bool Pause() => (K != null && (K.escapeKey.wasPressedThisFrame || K.pKey.wasPressedThisFrame)) || (Gp != null && Gp.startButton.wasPressedThisFrame);
    public static bool AnyKey() => (K != null && K.anyKey.wasPressedThisFrame) || (Ms != null && Ms.leftButton.wasPressedThisFrame) || (Gp != null && Gp.buttonSouth.wasPressedThisFrame);
    public static float CamRotate()
    {
        float r = 0;
        if (Ms != null && Ms.rightButton.isPressed) r -= Ms.delta.ReadValue().x * .008f;
        if (K != null) { if (K.zKey.isPressed) r += 2f * Time.unscaledDeltaTime; if (K.xKey.isPressed) r -= 2f * Time.unscaledDeltaTime; }
        if (Gp != null) r -= Gp.rightStick.ReadValue().x * 2f * Time.unscaledDeltaTime;
        return r;
    }
    public static float Zoom() => Ms != null ? Ms.scroll.ReadValue().y : 0f;
#else
    public static Vector2 Move()
    {
        var v = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        return Vector2.ClampMagnitude(v, 1f);
    }
    public static bool Shoot() => Input.GetMouseButton(0) || Input.GetKey(KeyCode.J);
    public static bool Jump() => Input.GetKeyDown(KeyCode.Space);
    public static bool Dash() => Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.K);
    public static bool Interact() => Input.GetKeyDown(KeyCode.E);
    public static bool Bloom() => Input.GetKeyDown(KeyCode.Q);
    public static bool Shield() => Input.GetKeyDown(KeyCode.F);
    public static bool Bomb() => Input.GetKeyDown(KeyCode.R);
    public static bool Pause() => Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
    public static bool AnyKey() => Input.anyKeyDown;
    public static float CamRotate()
    {
        float r = 0;
        if (Input.GetMouseButton(1)) r -= Input.GetAxis("Mouse X") * .08f;
        if (Input.GetKey(KeyCode.Z)) r += 2f * Time.unscaledDeltaTime;
        if (Input.GetKey(KeyCode.X)) r -= 2f * Time.unscaledDeltaTime;
        return r;
    }
    public static float Zoom() => Input.mouseScrollDelta.y;
#endif
}
