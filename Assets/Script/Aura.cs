using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Aura : MonoBehaviour
{
    Collider2D Zone;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Zone = GetComponent<Collider2D>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        Debug.Log(col.gameObject.name);
        if (col.CompareTag("Ennemis")) 
        {
            col.gameObject.GetComponent<LifeManager>().corDecreaseLifeLoop = col.gameObject.GetComponent<LifeManager>().DecreaseLifeLoop(1, 20);
            StartCoroutine(col.gameObject.GetComponent<LifeManager>().corDecreaseLifeLoop);
        }
        else
        {
            Debug.Log("no tag");
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {

        Debug.Log(col.gameObject.name + " Exit");


        StopCoroutine(col.gameObject.GetComponent<LifeManager>().corDecreaseLifeLoop); // corDecreaseLifeLoop
    }

    IEnumerator WaitOneFrame(float timeToWait)
    {
        //code
        yield return new WaitForSeconds(timeToWait);
        //code éventuel
    }


}
