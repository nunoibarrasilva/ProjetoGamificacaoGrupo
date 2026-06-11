//V3
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _rotationSpeed;

    private Animator _animator;
    private PlayerInputController _playerInputController;

    private bool _isMoving;

    private void Awake()
    {
        _playerInputController = GetComponent<PlayerInputController>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        HandleMovement();
        HandleAttackBlend();
    }

    private void HandleMovement()
    {
        Vector3 movementDirection = new Vector3(
            _playerInputController.MovementInputVector.x,
            0,
            _playerInputController.MovementInputVector.y
        );

        transform.position += movementDirection * Time.deltaTime * _speed;

        if (movementDirection != Vector3.zero)
        {
            if (!_isMoving)
            {
                _isMoving = true;
                _animator.CrossFadeInFixedTime("Walk", 0.2f, 0);
            }

            Quaternion toRotation = Quaternion.LookRotation(
                movementDirection,
                Vector3.up
            );

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                toRotation,
                _rotationSpeed * Time.deltaTime
            );
        }
        else
        {
            if (!_isMoving)
            {
                return;
            }

            _isMoving = false;
            _animator.CrossFadeInFixedTime("Idle", 0.2f, 0);
        }
    }

    private void HandleAttackBlend()
    {
        int attackLayerIndex = _animator.GetLayerIndex("Attack Layer");

        float currentLayerWeight = _animator.GetLayerWeight(attackLayerIndex);

        float targetLayerWeight =
            _playerInputController.IsAttacking() ? 1f : 0f;

        float newLayerWeight = Mathf.MoveTowards(
            currentLayerWeight,
            targetLayerWeight,
            Time.deltaTime * 5f
        );

        _animator.SetLayerWeight(
            attackLayerIndex,
            newLayerWeight
        );
    }
}

////v2
//using UnityEngine;

//public class PlayerController : MonoBehaviour
//{
//    [SerializeField]
//    private float _speed;

//    [SerializeField]
//    private float _rotationSpeed;

//    private Animator animator;
//    private PlayerInputController _playerInputController;

//    private void Awake()
//    {
//        _playerInputController = GetComponent<PlayerInputController>();
//    }
//    private void Start()
//    {
//        animator = GetComponent<Animator>();
//    }
//    private void Update()
//    {
//        // Direção do movimento
//        Vector3 movementDirection = new Vector3(
//            _playerInputController.MovementInputVector.x,
//            0,
//            _playerInputController.MovementInputVector.y
//        );

//        // Movimento
//        transform.position += movementDirection * Time.deltaTime * _speed;

//        // Rotação suave
//        if (movementDirection != Vector3.zero)
//        {
//            animator.SetBool("_isMoving", true);
//            Quaternion toRotation = Quaternion.LookRotation(movementDirection, Vector3.up);

//            transform.rotation = Quaternion.RotateTowards(
//                transform.rotation,
//                toRotation,
//                _rotationSpeed * Time.deltaTime
//            );
//        }
//        else
//        {
//            animator.SetBool("_isMoving", false);
//        }
//    }
//}
//V1
//using UnityEngine;


//public class PlayerController : MonoBehaviour
//{
//    [SerializeField]
//    private float _speed;
//    private float _rotationSpeed;
//    private PlayerInputController _playerInputController;

//    private void Awake()
//    {
//        _playerInputController = GetComponent<PlayerInputController>();
//    }

//    private void Update()
//    {
//        Vector3 positionChange = new Vector3(
//            _playerInputController.MovementInputVector.x, 
//            0,
//            _playerInputController.MovementInputVector.y)
//            * Time.deltaTime
//            * _speed;

//        transform.position += positionChange;


//    }
//}