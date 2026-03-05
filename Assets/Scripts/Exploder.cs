using UnityEngine;

public class Exploder : MonoBehaviour
{
    [Header("Параметры взрыва")]
    [SerializeField] private float _explosionRadius = 5f;
    [SerializeField] private float _explosionForce = 500f;

    public void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, _explosionRadius);
        foreach (Collider hit in colliders)
        {
            Rigidbody rigidbody = hit.GetComponent<Rigidbody>();
            if (rigidbody != null)
                rigidbody.AddExplosionForce(_explosionForce, transform.position, _explosionRadius);
        }
    } 
}