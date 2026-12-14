using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Items : MonoBehaviour
{
    public Item item;
    private Collider2D ItemCollider;
    private bool setuphasbeencalled;
    void Start()
    {
        if(!setuphasbeencalled)
        {
            setup();
        }
    }
    public void setup()
    {
        var PlaceHolder = Instantiate(item.ItemPlaceHolder);
        PlaceHolder.transform.position = transform.position;
        PlaceHolder.transform.parent = transform;
        this.ItemCollider = PlaceHolder.GetComponent<Collider2D>();
        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>().IgnoreCollisionsWithPlayer(ItemCollider, false);
        setuphasbeencalled = true;
    }
    void Update()
    {
        
    }
}
