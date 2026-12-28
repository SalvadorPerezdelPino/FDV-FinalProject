using UnityEngine;

public enum SpawnShape {Single, HorizontalLine, VerticalLine, DiagonalLine, Scattered}
public enum ObjectName {Coin, Enemy, Spike, BounceTable}

[CreateAssetMenu(fileName = "SpawnConfiguration", menuName = "Scriptable Objects/SpawnConfiguration")]
public class SpawnConfiguration : ScriptableObject
{
    public ObjectName objectName;

    [Range(0f, 1f)]
    public float spawnProbability;
    [Range(0f, 1f)]
    public float horizontalSpread = 1f;
    public int minSpawnPerWave;
    public int maxSpawnPerWave;
    public SpawnShape spawnShape;
    public float spacing;
    public GameObject prefab;
}
