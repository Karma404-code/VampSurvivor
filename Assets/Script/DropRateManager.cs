using UnityEngine;
using System.Collections.Generic;

public class DropRateManager : MonoBehaviour
{
    [System.Serializable]
    public class Drop
    {
        public string name;
        public GameObject itemPrefap;
        public float dropRate;
    }

    public List<Drop> drops;

    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded)
        {
            return;
        }

        float rand = Random.Range(0f, 100f);
        List<Drop> possibleDrops = new List<Drop>();

        foreach(Drop drop in drops) {
            if (rand <= drop.dropRate) {
                possibleDrops.Add(drop);
            }
        }
        if (possibleDrops.Count > 0) {
            Drop drop = possibleDrops[Random.Range(0, possibleDrops.Count)];
            Instantiate(drop.itemPrefap, transform.position, Quaternion.identity);
        }

    }
}
