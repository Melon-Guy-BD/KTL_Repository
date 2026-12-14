using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElectricityCount : MonoBehaviour
{
    public int OrbCount;
    public int lastorbcount;
    [SerializeField] private float FadeOut;
    [SerializeField] private SpriteRenderer SpriteCount;
    [SerializeField] private SpriteRenderer OrbPlaceHolder;
    [SerializeField] private List<Sprite> Counts;
    void Start()
    {
        OrbCount = 0;
    }

    private void ChangeInOrbs()
    {
        //print("test");
        SpriteCount.color = new Color(SpriteCount.color.r, SpriteCount.color.g, SpriteCount.color.b, 255);
        OrbPlaceHolder.color = new Color(OrbPlaceHolder.color.r, OrbPlaceHolder.color.g, OrbPlaceHolder.color.b, 255);
    }

    void Update()
    {
        if(lastorbcount != OrbCount)
        {
            ChangeInOrbs();
        }
        lastorbcount = OrbCount;
        if(OrbCount < 17 && OrbCount >= 0)
        {
            SpriteCount.sprite = Counts[OrbCount];
        }

        /*
        if(SpriteCount.color.a > 0)
        {
            SpriteCount.color = new Color(SpriteCount.color.r, SpriteCount.color.g, SpriteCount.color.b, SpriteCount.color.a - FadeOut * Time.deltaTime);
        }
        if (OrbPlaceHolder.color.a > 0)
        {
            SpriteCount.color = new Color(OrbPlaceHolder.color.r, OrbPlaceHolder.color.g, OrbPlaceHolder.color.b, OrbPlaceHolder.color.a - FadeOut * Time.deltaTime);
        }
        if (OrbPlaceHolder.color.a < 0)
        {
            OrbPlaceHolder.color = new Color(OrbPlaceHolder.color.r, OrbPlaceHolder.color.g, OrbPlaceHolder.color.b, 0);
        }
        if (SpriteCount.color.a < 0)
        {
            SpriteCount.color = new Color(SpriteCount.color.r, SpriteCount.color.g, SpriteCount.color.b, 0);
        }*/

    }
}
