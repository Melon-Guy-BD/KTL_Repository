using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "item", menuName = "Custom/ItemScript")]

public class Item : ScriptableObject
{
    public Sprite ItemSprite;
    public GameObject PhysicalItem;
    public GameObject ItemPlaceHolder; // Used for putting the item in the players hand but not actually putting like.. a bomb in the players hand just a Placeholder (like a uh um like a fake grenade/toy grendade then spawning in the real one when you wanna throw it also hi)
    public float Damage;
}
