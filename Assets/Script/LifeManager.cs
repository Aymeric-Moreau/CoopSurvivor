using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LifeManager : MonoBehaviour
{
    public float Vie = 100;
    public Text BarreDeVie;
    public IEnumerator corDecreaseLifeLoop;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void decreaseLife(float degat) { 
        Vie -= degat;
        BarreDeVie.text = Vie.ToString();
        if (Vie <= 0)
        {
            //Destroy(this);
            Object.Destroy(this.gameObject);
        }
        
    }

    public IEnumerator DecreaseLifeLoop(float delay , float degat, float duree = 0)
    {
        float waitTimer = 0;
        bool active = true;
        while (active)
        {
            yield return new WaitForSeconds(delay);
            decreaseLife(degat);
            if (duree != 0)
            {
                waitTimer += Time.deltaTime;
                if (waitTimer >= duree)
                {
                    active = false;
                    yield return null;
                }
            }

            
        }
        
    }
}
