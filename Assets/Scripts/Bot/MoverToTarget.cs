using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BotSettings))]
public class MoverToTarget : MonoBehaviour
{
    [SerializeField] private Transform _target;

    private BotSettings _settings;
    private IMovable _mover;

    private void Awake()
    {
        if (_target == null)
            throw new NullReferenceException(nameof(_target));
        
        _settings = GetComponent<BotSettings>();
        _mover = new BotMover(_settings, GetComponent<Rigidbody>());
    }

    private void FixedUpdate()
    {
        if (transform.position.IsEnoughClose(_target.position, _settings.TargetInaccuracy))
            return;
        
        Vector3 distance = _target.position - transform.position;
        distance.y = 0;
        Vector3 direction = distance.normalized;
        
        _mover.Move(direction);
    }
}
