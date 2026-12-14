using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    public int HP;
    [SerializeField] private SpriteRenderer healthsr;
    [SerializeField] private List<Sprite> HealthSprites;
    [SerializeField] private Animator DeathScreen;
    public bool dead;
    private bool Calleddead;
    void Start()
    {
        
    }

    public void Dead()
    {
        DeathScreen.Play("DeathFadeIn");
    }

    // Update is called once per frame
    void Update()
    {
        if(HP <= 0)
        {
            dead = true;
            if(!Calleddead)
            {
                Dead();
            }
        }
        if(HP >= 0)
        {
            healthsr.sprite = HealthSprites[HP];
        }
        if(dead)
        {
            if(Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene("World1");
            }
        }
    }
}
