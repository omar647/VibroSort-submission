using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;


public enum ObjectCategory {
    Concrete,
    Squishy,
    Chalky,
    Bruisy,
    Alien
}

public class ObjectGenerator : MonoBehaviour
{
    public int numObjsToSpawn = 20;
    public int minPerCat = 2;

    public Scoreboard scoreboard;
    private int leftToSpawn;

    public Material[] categoryMaterials;

    public GameObject[] bins;
    public GameObject[] objectPrefabs;

    private Collider spawnCollider;
    private readonly List<Rigidbody> spawned = new List<Rigidbody>();
    public float fallenBelowY = 0.45f;
    public float restSecBeforeReturn = 1f;
    private readonly Dictionary<Rigidbody, float> restingSince = new Dictionary<Rigidbody, float>();


    // Start is called before the first frame update
    void Start()
    {
        spawnCollider = this.GetComponent<Collider>();
        AssignBins();
    }

    public void AssignBins() {
        System.Random random = new System.Random();
        GameObject[] shuffledBins = bins.OrderBy(x => random.Next()).ToArray();
        for (int i = 0; i < shuffledBins.Length; i++) {
            shuffledBins[i].GetComponent<Renderer>().material = categoryMaterials[i];
            shuffledBins[i].transform.GetChild(0).GetComponent<BinCheck>().binCategory = (ObjectCategory)i;
        }
    }

    public void InstantiateObjects() {
        scoreboard.SetNumObjectsToSort(numObjsToSpawn);
        leftToSpawn = numObjsToSpawn;

        // Assures
        for (int i = 0; i < minPerCat; i++) {
            foreach (ObjectCategory oCat in (ObjectCategory[]) System.Enum.GetValues(typeof(ObjectCategory))) {
                leftToSpawn -= 1;
                Quaternion randomStartRot = Quaternion.Euler(Random.Range(0.0f, 360.0f), Random.Range(0.0f, 360.0f), Random.Range(0.0f, 360.0f));
                Vector3 randomStartPos = RandomPointInBounds(spawnCollider.bounds);
                GameObject currObj = Instantiate(objectPrefabs[(int)oCat], randomStartPos, randomStartRot);
                spawned.Add(currObj.GetComponent<Rigidbody>());
            }
        }
        while (leftToSpawn > 0) {
            leftToSpawn -= 1;
            Quaternion randomStartRot = Quaternion.Euler(Random.Range(0.0f, 360.0f), Random.Range(0.0f, 360.0f), Random.Range(0.0f, 360.0f));
            Vector3 randomStartPos = RandomPointInBounds(spawnCollider.bounds);
            GameObject currObj = Instantiate(objectPrefabs[Random.Range(0,4)], randomStartPos, randomStartRot);
            spawned.Add(currObj.GetComponent<Rigidbody>());
        }
    }

    // Update is called once per frame
    void Update()
    {
        foreach (Rigidbody rb in spawned)
        {
            if (rb == null || rb.isKinematic || rb.position.y > fallenBelowY || InABin(rb) || rb.velocity.sqrMagnitude > 0.01f)
            {
                restingSince.Remove(rb);
                continue;
            }
            if (!restingSince.TryGetValue(rb, out float since)) { restingSince[rb] = Time.time; continue; }
            if (Time.time - since < restSecBeforeReturn) continue;
            restingSince.Remove(rb);
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = RandomPointInBounds(spawnCollider.bounds);
        }
    }

    bool InABin(Rigidbody rb)
    {
        Bounds ob = rb.GetComponent<Collider>().bounds;
        foreach (GameObject bin in bins)
            if (bin.transform.GetChild(0).GetComponent<Collider>().bounds.Intersects(ob)) return true;
        return false;
    }

    public static Vector3 RandomPointInBounds(Bounds bounds) {
        return new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y),
            Random.Range(bounds.min.z, bounds.max.z)
        );
    }
}
