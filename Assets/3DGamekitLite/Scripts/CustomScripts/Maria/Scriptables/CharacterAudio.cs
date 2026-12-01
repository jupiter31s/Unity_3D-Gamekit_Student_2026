using UnityEngine;
using FMOD.Studio;
using FMODUnity;


[CreateAssetMenu(fileName = "CharacterAudio", menuName = "Scriptable Objects/CharacterAudio")]
public class CharacterAudio : ScriptableObject
{
    [Header("Foley Sounds")] 
    
    public EventReference footstepEvent;
    public EventReference jumpEvent;
    public EventReference landEvent;
    
    
    [Header("Attack Sounds")]

    public EventReference meleeAttackEvent;


    [Header("Damage Sounds")]
    public EventReference damageEvent;
    
    
}
