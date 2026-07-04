using UnityEngine;

public class Gates : MonoBehaviour
{
    [SerializeField, ReadOnly]
    private uint _score = 0;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Ура!!! Вы забили.");
        _score += 1;
        Destroy(other.gameObject);
    } 
}
