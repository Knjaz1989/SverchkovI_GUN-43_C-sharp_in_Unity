using UnityEngine;

public class Gates : MonoBehaviour
{
    [SerializeField, ReadOnly]
    private uint _score = 0;

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<Ball>(out _)) return;
        Debug.Log("Ура!!! Вы забили.");
        _score += 1;
        Destroy(other.gameObject);
    } 
}
