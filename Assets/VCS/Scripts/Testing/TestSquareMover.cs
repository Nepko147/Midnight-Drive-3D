using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

public class TestSquareMover : MonoBehaviour
{
    [SerializeField] private InputActionReference moveLeftActionRef;
    [SerializeField] private InputActionReference moveRightActionRef;
    [SerializeField] private float moveSpeed = 2f;

    private InputManager inputManager;
    private InputAction moveLeftAction;
    private InputAction moveRightAction;

    [Inject]
    public void Construct(InputManager _inputManager)
    {
        inputManager = _inputManager;
    }

    private void Start()
    {
        if (inputManager != null)
        {
            moveLeftAction = inputManager.GetAction(moveLeftActionRef);
            moveRightAction = inputManager.GetAction(moveRightActionRef);
        }
    }

    private void Update()
    {
        if (moveLeftAction != null && moveRightAction != null)
        {
            float _direction = 0f;

            if (moveLeftAction.IsPressed()) 
            {
                _direction -= 1f;
            }

            if (moveRightAction.IsPressed()) 
            {
                _direction += 1f;
            }

            transform.Translate(Vector3.right * (_direction * moveSpeed * Time.deltaTime));
        }
    }
}
