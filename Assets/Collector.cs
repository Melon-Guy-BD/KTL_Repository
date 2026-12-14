using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collector : MonoBehaviour
{
    public int Collected;
    [SerializeField] private SpriteRenderer CountSign;
    [SerializeField] private List<Sprite> countSprites;
    void Start()
    {
        
    }

    void Update()
    {
        if (Collected < 11)
        {
            CountSign.sprite = countSprites[Collected];
        }
    }
}
