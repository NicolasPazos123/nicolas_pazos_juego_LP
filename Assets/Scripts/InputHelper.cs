using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

// Lee el teclado. Funciona tanto con el Input Manager clasico
// (Input.GetAxisRaw, como en las diapositivas) como con el Input System nuevo.
public static class InputHelper
{
    public static float Horizontal()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        var k = Keyboard.current;
        if (k == null) return 0f;
        float v = 0f;
        if (k.leftArrowKey.isPressed || k.aKey.isPressed) v -= 1f;
        if (k.rightArrowKey.isPressed || k.dKey.isPressed) v += 1f;
        return v;
#else
        return Input.GetAxisRaw("Horizontal"); // -1 izquierda, 0 quieto, 1 derecha
#endif
    }

    public static bool JumpPressed()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        var k = Keyboard.current;
        return k != null && (k.spaceKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame);
#else
        return Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W);
#endif
    }

    public static bool RestartPressed()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        var k = Keyboard.current;
        return k != null && (k.rKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Return);
#endif
    }
}
