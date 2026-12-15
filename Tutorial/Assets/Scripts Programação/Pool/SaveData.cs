using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int currentLevel = 1;

    public int coinsAtCurrentLevel;

    public bool hasPlayerPosition;

    public float playerX;
    public float playerY;
    public float playerZ;

    public bool hasCheckpoint;
    public int checkpointLevel;
    
    public float checkpointX;
    public float checkpointY;
    public float checkpointZ;

    public int coinsAtCheckpoint;

    public List<string> collectedCoins = new List<string>();

    public List<string> checkpointCollectedCoins = new List<string>();
}