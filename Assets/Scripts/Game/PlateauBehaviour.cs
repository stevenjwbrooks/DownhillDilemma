using System.Collections.Generic;
using UnityEngine;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// MonoBehaviour on the plateau mesh GameObject. Tracks plateau data and its current riders.
    /// </summary>
    public class PlateauBehaviour : MonoBehaviour
    {
        private PlateauData data;
        private readonly List<RiderBehaviour> riders = new();

        /// <summary>The structural data associated with this plateau.</summary>
        public PlateauData Data => data;

        /// <summary>Current number of riders on this plateau.</summary>
        public int RiderCount => riders.Count;

        /// <summary>Initializes the plateau with its data.</summary>
        public void Initialize(PlateauData plateauData)
        {
            data = plateauData;
            transform.position = plateauData.WorldPosition;
        }

        /// <summary>Tries to add a rider to this plateau. Returns false if the rider is already present.</summary>
        public bool TryAddRider(RiderBehaviour rider)
        {
            if (riders.Contains(rider)) return false;
            riders.Add(rider);
            return true;
        }

        /// <summary>Removes a rider from this plateau.</summary>
        public void RemoveRider(RiderBehaviour rider)
        {
            riders.Remove(rider);
        }
    }
}
