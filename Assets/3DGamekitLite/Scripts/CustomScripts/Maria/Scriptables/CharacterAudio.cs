using UnityEngine;
using FMOD.Studio;
using FMODUnity;


[CreateAssetMenu(fileName = "CharacterAudio", menuName = "Scriptable Objects/CharacterAudio")]
public class CharacterAudio : ScriptableObject
{
    [Header("Foley Sounds")] 
    
    [SerializeField] private EventReference footstepEvent;
    [SerializeField] private EventReference jumpEvent;
    [SerializeField] private EventReference landEvent;
    
    
    [Header("Attack Sounds")]
    
    [SerializeField] private EventReference meleeAttack;
}
