using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _rotSpeed;
    [SerializeField] private int _playerNumber;
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private Transform _gunPoint;
    private PlayerMovement _input;
    // Start is called before the first frame update
    void Start()
    {
        InitializeInputs();
    }

    // Update is called once per frame
    void Update()
    {
        Movement(_playerNumber);
        Attack(_playerNumber);
    }

    void Movement(int ID)
    {
        float move = 0;
        float rotate = 0;
        switch (ID)
        {
            case 1:
                move = _input.Player.Movement_1.ReadValue<Vector2>().y;
                rotate = _input.Player.Movement_1.ReadValue<Vector2>().x;
                break;
            case 2:
                move = _input.Player.Movement_2.ReadValue<Vector2>().y;
                rotate = _input.Player.Movement_2.ReadValue<Vector2>().x;
                break;
        }

        transform.Translate(new Vector3(move, 0, 0) * Time.deltaTime * _speed, Space.Self);
        transform.Rotate(new Vector3(0, rotate, 0) * Time.deltaTime * _rotSpeed, Space.Self);
    }

    void Attack(int ID)
    {
        switch (ID)
        {
            case 1:
                if (_input.Player.Shoot_1.IsPressed())
                {
                    Instantiate(_bulletPrefab, _gunPoint.position, _gunPoint.rotation);
                }
                break;
            case 2:
                if (_input.Player.Shoot_2.IsPressed())
                {
                    Instantiate(_bulletPrefab, _gunPoint.position, _gunPoint.rotation);
                }
                break;

        }
    }

    void InitializeInputs()
    {
        _input = new PlayerMovement();
        _input.Player.Enable();
    }
}
