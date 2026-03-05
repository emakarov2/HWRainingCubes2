using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Cube : MonoBehaviour, IResettable
{
    private Timer _timer;
    private Rigidbody _rigidbody;
    private ColorChanger _colorChanger;

    public event Action<Cube> TimeWasted;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _timer = new Timer(this);
        _colorChanger = GetComponent<ColorChanger>();
    }

    private void OnEnable()
    {
        _timer.Wasted += OnTimeWasted;        
    }

    private void OnDisable()
    {
        _timer.Wasted -= OnTimeWasted;
        _timer.Stop();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_colorChanger != null && collision.gameObject.TryGetComponent(out Platform platform))
        {
            bool colorApplied = _colorChanger.TryApplyRandomColor();

            if (colorApplied)
            {
                _timer.Start();
            }
        }
    }

    public void Reset()
    {
        if (_rigidbody != null)
        {
            _rigidbody.velocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
            _rigidbody.rotation = Quaternion.identity;
        }

        _timer.Stop();

        _colorChanger?.ResetColor();
    }

    private void OnTimeWasted()
    {
        TimeWasted?.Invoke(this);
    }
}