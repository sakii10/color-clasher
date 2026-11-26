using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomMatGen : MonoBehaviour
{
    public GameObject[] obstacles;

    // Start is called before the first frame update
    void Start()
    {
        List<Color> color = new List<Color> { Color.red, Color.blue, Color.cyan, Color.green };

        obstacles = new GameObject[color.Count];

        for (int i = 0; i < color.Count; i++)
        {
            obstacles[i] = transform.GetChild(i).gameObject;
        }

        foreach (GameObject obs in obstacles)
        {
            Color randomColor = color[Random.Range(0, color.Count)];
            obs.GetComponent<Renderer>().material.color = randomColor;
            color.Remove(randomColor);
        }
        if (transform.name.Equals("Player"))
        {
            Color randomColor = color[Random.Range(0, color.Count)];
            GetComponent<Renderer>().material.color = randomColor;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
