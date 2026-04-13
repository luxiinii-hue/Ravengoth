using UnityEngine;

[CreateAssetMenu(fileName = "AudioData", menuName = "Ravengoth/AudioData")]
public class AudioData : ScriptableObject
{
    [Header("Background Music")]
    public AudioClip menuMusic;
    public AudioClip[] campMusic;    // randomly picked on camp enter
    public AudioClip[] battleMusic;  // randomly picked per level

    [Header("Combat SFX")]
    public AudioClip meleeSwipe;
    public AudioClip dashWhoosh;
    public AudioClip bloodFrenzyActivate;
    public AudioClip tendrilPull;
    public AudioClip starShot;
    public AudioClip supernova;
    public AudioClip teleport;
    public AudioClip lightningAutoAttack;

    [Header("Impact SFX")]
    public AudioClip[] enemyHit;     // random variation
    public AudioClip[] enemyDeath;
    public AudioClip playerHit;
    public AudioClip criticalHit;

    [Header("UI SFX")]
    public AudioClip buttonClick;
    public AudioClip waveAnnounce;
    public AudioClip levelComplete;
    public AudioClip goldPickup;
    public AudioClip healthPickup;

    [Header("Ambient")]
    public AudioClip[] ambientLoops;
}
