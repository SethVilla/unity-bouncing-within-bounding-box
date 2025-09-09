using System.Collections.Generic;
using UnityEngine;

public class SceneController : MonoBehaviour
{
    public List<GameObject> Prefabs;
    public GameObject BoundingVolume;

    void Start()
    {
        Vector3 size = BoundingVolume.transform.localScale / 2.0f;

        foreach (GameObject prefab in Prefabs)
        {
            // Pick a random spot inside the BoundingVolume.
            Vector3 pos = new Vector3(
                Random.Range(-size.x, size.x),
                Random.Range(-size.y, size.y),
                Random.Range(-size.z, size.z));

            // Create an instance of the prefab.
            GameObject obj = Instantiate(prefab, pos, Quaternion.identity);

            // Initialize the move component.
            Move move_component = obj.GetComponent<Move>();
            move_component.BoundingVolume = BoundingVolume;
            move_component.Velocity = new Vector3(
                Random.Range(-4.0f, 4.0f),
                Random.Range(-4.0f, 4.0f),
                Random.Range(-4.0f, 4.0f));

        }      
    }
}