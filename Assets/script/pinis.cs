using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class pinis : MonoBehaviour
{
    [SerializeField] private int GemsKolek;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            if (GemsKolek > GameManager.instance.ReturnScore())
            {
                return;
            }

            scenecontroller.instance.LevelSelect();
        }
    }


















}
