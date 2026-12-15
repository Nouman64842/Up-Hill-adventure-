using UnityEngine;

/// Settings of one mission. Edit the three assets in Assets/Missions to change the difficulty.
[CreateAssetMenu(menuName = "Hill Climb/Mission Config")]
public class MissionConfig : ScriptableObject
{
    [Header("Information shown to the player")]
    public string missionName = "New Mission";
    public string difficulty = "Easy";
    [TextArea] public string objective = "Reach the finish flag.";
    public Sprite cardPicture;

    [Header("Track")]
    public TerrainTrack trackPrefab;

    [Header("Difficulty")]
    public float fuelCapacity = 100f;
    [Tooltip("Fuel used every second while a pedal is pressed.")]
    public float fuelUsePerSecond = 2f;
    [Tooltip("Fuel added by one fuel can.")]
    public float fuelPerCan = 40f;
    public int coinValue = 10;
    [Tooltip("Score lost when hitting a rock or crate hard.")]
    public int obstaclePenalty = 5;

    [Header("Background")]
    public Sprite skySprite;
    public Sprite farSprite;
    public Sprite nearSprite;
}
