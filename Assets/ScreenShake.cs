using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    [SerializeField] private float ShakeDuration;
    [SerializeField] private AnimationCurve Curve;
    public bool ShakeScreen;
    public bool isShaking;


    IEnumerator Shaking()
    {
        isShaking = true;
        Vector3 startPos = transform.position;
        float Timepassed = 0f;

        while (Timepassed < ShakeDuration)
        {
            Timepassed += Time.deltaTime;
            float Amount = Curve.Evaluate(Timepassed / ShakeDuration);
            transform.position = startPos + Random.insideUnitSphere * Amount;
            yield return null;
        }
        isShaking = false;
        transform.position = startPos;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (ShakeScreen)
        {
            ShakeScreen = false;
            StartCoroutine(Shaking());
        }   
    }
}
