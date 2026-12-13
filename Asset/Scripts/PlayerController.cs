using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("移動參數")]
    public float moveSpeed = 10f;
    public float boundaryX = 8f;

    void Update()
    {
        if (GameDirector.Instance != null && GameDirector.Instance.isGameOver) return;

        float moveInput = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                moveInput -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                moveInput += 1f;
        }

        Vector3 newPosition = transform.position + Vector3.right * moveInput * moveSpeed * Time.deltaTime;
        newPosition.x = Mathf.Clamp(newPosition.x, -boundaryX, boundaryX);
        transform.position = newPosition;
    }
}