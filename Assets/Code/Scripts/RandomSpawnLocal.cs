using UnityEngine;
using UnityEngine.InputSystem;

public class RandomSpawnLocal : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject ItemPrefab;
    public LayerMask PlayerLayer;
    public float radius = 1;

    void Start()
    {
        SpawnRandom();
    }

    void SpawnRandom()
    {
        bool validPos = false;
        UnityEngine.Vector3 randomPos = UnityEngine.Vector3.zero;

        while (!validPos)
        {
            randomPos = Random.insideUnitCircle * radius;

            if (!Physics2D.OverlapCircle(randomPos, 1.5f, PlayerLayer))
            {
                validPos = true;
            }
            else
            {
                Debug.Log("OVERLAP");
                randomPos = Random.insideUnitCircle * radius;
            }
        }
        
        if (validPos)
        {
            Instantiate(ItemPrefab, randomPos, Quaternion.identity);
        }
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(this.transform.position, radius);
    }
}
