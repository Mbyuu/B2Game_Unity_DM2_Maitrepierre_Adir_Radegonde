using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject mobPrefab;
    public float intervalle = 5f;

    private float timer = 0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= intervalle)
        {
            Instantiate(mobPrefab, transform.position, Quaternion.identity);
            timer = 0f;
        }
    }
}
