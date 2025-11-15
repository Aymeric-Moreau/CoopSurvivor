using System.Collections;
using UnityEngine;

public class GestionEnnemis : MonoBehaviour
{
    public GameObject[] zoneSpawn;
    public Transform[] ZoneSpawnCo;
    public GameObject[] ennemis;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnEnnemis());
    }

    // Update is called once per frame
    void Update()
    {
        //Vector3 spawnPos = new(
        //    Random.Range(transform.position.x - transform.localScale.x * .511f,
        //                 transform.position.x + transform.localScale.x * .511f),
        //    Random.Range(transform.position.y - transform.localScale.y * .511f,
        //                 transform.position.y + transform.localScale.y * .511f));

       
    }

    public IEnumerator SpawnEnnemis()
    {
        while (true)
        {
            yield return new WaitForSeconds(1);

            GameObject ennemisChosed = ennemis[Random.Range(0, ennemis.Length - 1)];
            Transform zoneChosed = ZoneSpawnCo[Random.Range(0, ZoneSpawnCo.Length - 1)];


            Instantiate(ennemisChosed, new Vector3(Random.Range(zoneChosed.position.x - zoneChosed.localScale.x * .511f,
                             zoneChosed.position.x + zoneChosed.localScale.x * .511f), Random.Range(zoneChosed.position.y - zoneChosed.localScale.y * .511f,
                             zoneChosed.position.y + zoneChosed.localScale.y * .511f), zoneChosed.position.z), Quaternion.identity);
        }
        

    }
}
