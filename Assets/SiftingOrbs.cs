using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SiftingOrbs : MonoBehaviour
{
    [SerializeField] private ElectricityCount EC;
    [SerializeField] private ScreenShake OrbShake;
    [SerializeField] private ScreenShake SignShake;
    [SerializeField] private GameObject FakeOrb;
    [SerializeField] private Transform FakeOrbSpawnPoint;
    [SerializeField] private Collector collection;
    public bool win;
    private bool calledWin;
    [Header("EndAnimation")]

    [SerializeField] private Animator Bomb;
    [SerializeField] private Animator ThankYouSoMuchForPlayingMyGame;
    [SerializeField] private AudioSource Absorb;
    [SerializeField] private AudioSource BigExplosion;
    [SerializeField] private bool sifting;
    void Start()
    {
        
    }

    // !#CrazyLoreInTheGameFiles

    private void EndGame()
    {
        BigExplosion.Play();
        Bomb.Play("Explosion");
        ThankYouSoMuchForPlayingMyGame.Play("Win");
    }

    private void Update()
    {
        if(collection.Collected >= 10)
        {
            win = true;
            if(!calledWin)
            {
                EndGame();
                calledWin = true;
            }
        }
    }

    private IEnumerator SortOrbs()
    {
        sifting = true;
        if (EC.OrbCount > 0)
        {
            var e = EC.OrbCount;
            for (int i = 0; i < e; i++)
            {
                SortOrb();
                yield return new WaitForSeconds(0.3f + (i * 0.01f));
            }
        }
        sifting = false;
    }
    private void SortOrb()
    {
        if(!win)
        {
            var FO = Instantiate(FakeOrb);
            FO.transform.position = FakeOrbSpawnPoint.position;
            Invoke("Shake", 0.2f);
            EC.OrbCount--;
            collection.Collected++;
        }
    }
    private void Shake()
    {
        Absorb.pitch = Random.RandomRange(0.8f, 1.1f);  
        Absorb.Play();
        if(OrbShake.isShaking)
        {
            OrbShake.StopAllCoroutines();
            SignShake.StopAllCoroutines();
        }
        OrbShake.ShakeScreen = true;
        SignShake.ShakeScreen = true;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if(collision is BoxCollider2D)
            {
                if(!sifting)
                {
                    StartCoroutine(SortOrbs());
                }
            }
        }
    }
}
