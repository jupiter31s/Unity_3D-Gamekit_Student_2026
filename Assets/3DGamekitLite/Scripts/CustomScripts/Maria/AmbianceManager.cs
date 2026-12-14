using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;


public enum AmbianceType
{
    None, Jungle, Cave
}

public class AmbianceManager : MonoBehaviour
{
    public static AmbianceManager Instance { get; private set; }

    [SerializeField] private AmbianceType currentAmbiance = AmbianceType.None;
    
    [SerializeField] private StudioEventEmitter currentEmitter, weatherEmitter, jungleEmitter, caveEmitter;
    
    private GameObject playerObject;
    
    
    
    private void Awake()
    {
        //Singleton pattern setup, makes sure that there are only one instance of this class
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
        DontDestroyOnLoad(this);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Finds the player object with reference to its tag
        playerObject = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        
        transform.position = playerObject.transform.position;
    }


    public void GetEmitter(AmbianceType ambianceType)
    {
        //Compares the incoming AmbianceType and sets the currentEmitter to the corresponding AmbianceEmitter
        switch (ambianceType)
        {
            case AmbianceType.None:
                break;
            
            case AmbianceType.Jungle:
                currentEmitter = jungleEmitter;
                break;
            
            case AmbianceType.Cave:
                currentEmitter = caveEmitter;
                break;
        }
    }
    
    
    
    public void PlayAmbiance(AmbianceType ambType)
    {
        currentAmbiance = ambType;
        Debug.Log("Current ambiance is: " + ambType);
        
        GetEmitter(ambType);
        currentEmitter.Play();

        //if (currentEmitter != currentEmitter)
        {
            //currentEmitter.Stop();
        }
        //make new enum to be able to turn off the sound and on?
    }
    
}
