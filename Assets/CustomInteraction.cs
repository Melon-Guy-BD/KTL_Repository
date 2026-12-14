using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomInteraction : MonoBehaviour
{
    [SerializeField] private GameObject Add;
    [SerializeField] private GameObject Static;
    private bool called;
    void Start()
    {
        
    }
    private void CallChange()
    {
        called = true;
        Invoke("Statics", 0.4f);
    }
    private void Statics()
    {
        Add.SetActive(false);
        Static.SetActive(true);
        Destroy(Static, 0.4f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (collision is BoxCollider2D)
            {
                if(!called)
                {
                    CallChange();
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
