using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CRAZY : MonoBehaviour
{
    [SerializeField] private GameObject Bombs;
    [SerializeField] private int amount;
    [SerializeField] private float interval;

    private float fixedDeltaTime;
    void Start()
    {
        fixedDeltaTime = Time.fixedDeltaTime;
    }

    public IEnumerator GoCrazy()
    {
        Time.timeScale = 0.5f;
        Time.fixedDeltaTime = fixedDeltaTime * Time.timeScale;
        for (int j = 0; j < 5; j++)
        {
            for (int i = 0; i < amount; i++)
            {
                shoot((360 / amount) * (i + 1));
                shoot(180-((360 / amount) * (i + 1)));
                yield return new WaitForSeconds(interval);

            }
            Time.timeScale = 0.5f + (j * 0.1f);
            Time.fixedDeltaTime = fixedDeltaTime * Time.timeScale;
        }
        Time.timeScale = 1f;
        Time.fixedDeltaTime = fixedDeltaTime * Time.timeScale;
    }

    private void shoot(float dir)
    {
        var b = Instantiate(Bombs);
        b.transform.position = transform.position;
        b.transform.eulerAngles = new Vector3(0, 0, dir);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.V))
        {
            StartCoroutine(GoCrazy());
        }
    }
}
