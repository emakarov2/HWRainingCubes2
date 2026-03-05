using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
[RequireComponent(typeof(Rigidbody))]
public class Bomb : MonoBehaviour, IResettable
{
    [Header("Параметры взрыва")]
    [SerializeField] private float _explosionRadius = 5f;
    [SerializeField] private float _explosionForce = 500f;

    [Header("Время жизни")]
    [SerializeField] private float _minLifeTime = 2f;
    [SerializeField] private float _maxLifeTime = 5f;

    private Renderer _renderer;
    private Rigidbody _rigidbody;
    private Material _material;
    private Coroutine _lifeCoroutine;

    private readonly Color _originalColor = new Color(0, 0, 0, 1f);

    public event System.Action<Bomb> Exploded;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _rigidbody = GetComponent<Rigidbody>();

        _material = _renderer.material;
        _material.shader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
        if (_material.shader == null)

            _material.color = _originalColor;
    }

    private void OnEnable()
    {

        float lifeTime = Random.Range(_minLifeTime, _maxLifeTime);

        _lifeCoroutine = StartCoroutine(LifeRoutine(lifeTime));
    }

    private void OnDisable()
    {
        if (_lifeCoroutine != null)
        {
            StopCoroutine(_lifeCoroutine);
            _lifeCoroutine = null;
        }
    }

    private IEnumerator LifeRoutine(float lifetime)
    {
        float elapsed = 0f;
        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / lifetime);

            _material.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        Explode();
        Exploded?.Invoke(this);
    }

    private void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, _explosionRadius);

        foreach (Collider hit in colliders)
        {
            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb != null)
                rb.AddExplosionForce(_explosionForce, transform.position, _explosionRadius);
        }
    }

    public void Reset()
    {
        _material.color = _originalColor;
        if (_rigidbody != null)
        {
            _rigidbody.velocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
            _rigidbody.rotation = Quaternion.identity;
        }
    }
}