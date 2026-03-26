using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using DG.Tweening;
public class PlayerController : MonoBehaviour
{

    //private Animator _animator;
    private bool _isMoving;
    private float _blend;
    private float _range;
    private Rigidbody _rigidbody;
    private Transform _transform;
    [Range(0, 13)]
    //[SerializeField] private float _rotSpeed;
    [SerializeField] private float forwardSpeed;
    [SerializeField] private FloatingJoystick _floatingJoystick;
    //[SerializeField] private Transform _poleTransform;

    public bool IsMoving => _isMoving;
    public float ForwardSpeed => forwardSpeed;

    void Start()
    {
        _transform = transform;
        _rigidbody = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        Move();
    }

    private void Move()
    {
        //_floatingJoystick.SnapX = false;
        //_floatingJoystick.SnapY = false;
        Vector2 input = _floatingJoystick.Direction;
        //float angle = Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg;
        //if (angle != 0)
        //{
        //    Quaternion rot = Quaternion.Euler(angle * Vector3.up);
        //    _transform.rotation = Quaternion.Slerp(_transform.rotation, rot, _rotSpeed * Time.deltaTime);
        //}
        //Vector3 dir = _transform.position - _poleTransform.position + new Vector3(input.x, 0, input.y);
        //r = 1;
        //if (dir.sqrMagnitude > _range * _range) r = 0;
        _rigidbody.velocity = new Vector3(input.x, 0, input.y) * forwardSpeed;
        //Vector3 desiredPos = _transform.position;
        //_transform.position = desiredPos;
        //float animValue = input.magnitude;
        //_isMoving = animValue > 0f;
        //_blend = Mathf.Lerp(animValue, _blend, .2f);
        //_animator.SetFloat("Blend", _blend);
    }
}

public enum PlayerState
{
    Idle,
    Walk
}
