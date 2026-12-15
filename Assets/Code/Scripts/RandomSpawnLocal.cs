using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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
        for (int i = 0; i < 100; i++)
        {
            Vector3 randomPos = transform.position +
                                (Vector3)(Random.insideUnitCircle * radius);

            if (!Physics2D.OverlapCircle(randomPos, 1.5f, PlayerLayer))
            {
                GameObject bank = Instantiate(ItemPrefab, randomPos, Quaternion.identity);
                SceneManager.MoveGameObjectToScene(bank, gameObject.scene);
                return;
            }
        }

        Debug.LogWarning("Could not find a valid spawn position!");

        /*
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
        }*/

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(this.transform.position, radius);
    }
}
