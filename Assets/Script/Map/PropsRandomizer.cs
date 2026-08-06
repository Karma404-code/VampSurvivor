using UnityEngine;
using System.Collections.Generic;

public class PropsRandomizer : MonoBehaviour
{
    public List<GameObject> propSpawnPoints;
    public List<GameObject> propsPrefab;

    void Start()
    {
        SpawnProps();
    }

    void SpawnProps()
    {
        foreach( GameObject sp in propSpawnPoints )
        {
            int rand = Random.Range(0, propsPrefab.Count);
            GameObject props = Instantiate(propsPrefab[rand], sp.transform.position, Quaternion.identity);
            props.transform.parent = sp.transform;
        }
    }

}
