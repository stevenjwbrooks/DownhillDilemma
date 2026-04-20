using System.Collections.Generic;
using UnityEngine;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// Plain C# class holding a plateau's world data. Not a MonoBehaviour.
    /// </summary>
    public class PlateauData
    {
        public Vector3 WorldPosition;
        public int ElevationIndex;
        public List<Vector3> ConnectionPoints = new();
        public List<ChairliftBehaviour> PlacedChairlifts = new();
    }
}
