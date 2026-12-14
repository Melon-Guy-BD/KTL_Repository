using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeOut : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private float Speed;
    void Update()
    {
        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, sr.color.a - Speed * Time.deltaTime);
    }
}
