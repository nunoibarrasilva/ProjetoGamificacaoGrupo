//V2
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    public Vector2 MovementInputVector { get; private set; }

    private Animator _animator;
    private bool _isAttacking;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        MovementInputVector = context.ReadValue<Vector2>();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed && !_isAttacking)
        {
            _isAttacking = true;

            int attackLayerIndex = _animator.GetLayerIndex("Attack Layer");

            _animator.CrossFadeInFixedTime(
                "Lumbering",
                0.1f,
                attackLayerIndex
            );

            StartCoroutine(ResetAttackState());
        }
    }

    private System.Collections.IEnumerator ResetAttackState()
    {
        yield return new WaitForSeconds(1f);

        _isAttacking = false;
    }

    public bool IsAttacking()
    {
        return _isAttacking;
    }
}

//V1
//using UnityEngine;
//using UnityEngine.InputSystem;

//public class PlayerInputController : MonoBehaviour
//{
//    public Vector2 MovementInputVector { get; private set; }

//    private void OnMove(InputValue inputValue)
//    {
//        MovementInputVector = inputValue.Get<Vector2>();
//    }
//}