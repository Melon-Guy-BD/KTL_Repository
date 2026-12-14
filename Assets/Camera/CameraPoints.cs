using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraPoints : MonoBehaviour
{
    public Vector2 PointIndex;
    [SerializeField] private List<Transform> points;
    [SerializeField] private ScreenShake SS;
    void Start()
    {
        var x = GameObject.FindGameObjectsWithTag("CameraPoints");
        for(int i = 0; i < x.Length; i++)
        {
            points.Add(x[i].transform);
        }
        UpdatePosition();
    }

    public void UpdatePosition()
    {
        for (int i = 0; i < points.Count; i++)
        {
            if (points[i].gameObject.GetComponent<CamPoint>().IndexPosition == PointIndex)
            {
                SS.StopAllCoroutines();
                transform.position = points[i].position;
                return;
            }
        }
    }

    void Update()
    {
        
    }
}
