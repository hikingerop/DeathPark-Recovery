// Stage37.1 game code recovery (RECOVERED from metadata, Assembly-CSharp). [Serializable] = type flag in the metadata.
using System;

[Serializable]
public enum PlayerStartPoint
{
    Respawn = 0,
    ParkAfterBuilding = 1,
    ParkAfterTent = 2,
    BuildingAfterPark = 3,
    BuildingAfterLabyrinth = 4,
    BuildingAfterFiveRooms = 5,
    LabyrinthAfterBuilding = 6,
    TentAfterPark = 7,
    Test = 8,
    SavePointPark = 9,
    SavePointBuilding = 10,
    SavePointBasement = 11,
    SavePointTent = 12
}
