using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrapplePoint : MonoBehaviour
{
    public bool chosen;
    public bool CanBeChosen;
    [SerializeField] private SpriteRenderer sprite;
    private Color spriteC;
    void Start()
    {
         
    }

    // Update is called once per frame
    void Update()
    {
        if (CanBeChosen)
        {
            spriteC = Color.white;
        }
        else
        {
            spriteC = Color.gray;
        }
        if(chosen)
        {
            spriteC = Color.yellow;
        }
        sprite.color = spriteC;
    }
}
