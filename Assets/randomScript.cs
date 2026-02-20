using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class randomScript : MonoBehaviour
{
    public GameObject[] things;
    //private List<Vector2> posList;
    List<Vector2> posList = new List<Vector2>();

    void Start()
    {
        for (int i = 0; i < things.Length; i++)
        {
            posList.Add(things[i].transform.position);
        }

        for (int i = 0; i < posList.Count; i++)
        {
            Vector2 temp = posList[i];
            int randomIndex = Random.Range(i, posList.Count);
            posList[i] = posList[randomIndex];
            posList[randomIndex] = temp;
        }

        for (int i = 0; i < things.Length; i++)
        {
            things[i].transform.position = posList[i];
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
