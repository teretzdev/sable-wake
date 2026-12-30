using UnityEngine.InputSystem;
using UnityEngine;

public class MovePlayer : MonoBehaviour
{
    Vector2 moveVal;
    Vector2 lookVal;
    public float moveSpeed;
    public float lookSpeed;

    public void OnMove(InputValue value)
    {
        moveVal = value.Get<Vector2>();
    }

    public void OnLook(InputValue value)
    {
        lookVal = value.Get<Vector2>();
    }

    void Update()
    {
        transform.Rotate(new Vector3(0, lookVal.x, 0) * lookSpeed);

        Vector3 forward = Vector3.forward * moveVal.y;
        Vector3 side = Vector3.right * moveVal.x;

        Vector3 position = (forward + side) * moveSpeed;

        transform.Translate(position * Time.deltaTime);
    }
}