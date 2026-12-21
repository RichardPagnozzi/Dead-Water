using UnityEngine;
using UnityEngine.InputSystem;

// Attach to the controller parent; model should face local +Z.
public class ArcadeBoatFlat : MonoBehaviour
{
    [Min(0)] public float forwardSpeed = 7f;
    [Min(0)] public float reverseSpeed = 4f;
    [Min(0)] public float turnSpeed = 140f;
    public float waterLevel = 0f;
    public float boatHeightAboveWater = 0.2f;

    // Steer the boat with the keyboard and keep it at the configured water height.
    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        float forward = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
            - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
        float turn = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
            - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);

        transform.Rotate(0f, turn * turnSpeed * Time.deltaTime, 0f, Space.World);
        float speed = forward >= 0 ? forwardSpeed : reverseSpeed;
        Vector3 position = transform.position + transform.forward * (forward * speed * Time.deltaTime);
        position.y = waterLevel + boatHeightAboveWater;
        transform.position = position;
    }
}
