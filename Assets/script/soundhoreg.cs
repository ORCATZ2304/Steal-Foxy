using System;
using UnityEngine;

public class soundhoreg : MonoBehaviour
{
    public static soundhoreg instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }

    [SerializeField] private AudioSource Horeg;

    private void Start()
    {
        Horeg.Play();
    }
}
