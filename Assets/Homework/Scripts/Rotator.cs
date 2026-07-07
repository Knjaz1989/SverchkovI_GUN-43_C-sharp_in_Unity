using System.Collections;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField]
    private Vector3 _rotate;

    private Rigidbody _rigidbody;

    // Start is called before the first frame update
    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.isKinematic = true;
        StartCoroutine(DoRotate());
    }

    private IEnumerator DoRotate()
    {
        var wait = new WaitForFixedUpdate(); // один раз, до цикла
        while (true)
        {
            _rigidbody.MoveRotation(_rigidbody.rotation * Quaternion.Euler(_rotate * Time.fixedDeltaTime));
            yield return wait; // просто используем готовый объект, без пересоздания
        }
    }
}
