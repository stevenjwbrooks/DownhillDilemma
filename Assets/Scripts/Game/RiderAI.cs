using System.Collections.Generic;
using UnityEngine;

namespace DownhillDilemma.Game
{
    /// <summary>
    /// Drives the rider state machine. Handles state transitions and movement along trails and chairlifts.
    /// </summary>
    [RequireComponent(typeof(RiderBehaviour))]
    public class RiderAI : MonoBehaviour
    {
        private const float ArrivalThreshold = 0.5f;

        private RiderBehaviour rider;
        private PlateauBehaviour currentPlateau;
        private ChairliftBehaviour assignedLift;
        private TrailBehaviour currentTrail;
        private float trailProgress;

        private void Awake()
        {
            rider = GetComponent<RiderBehaviour>();
        }

        /// <summary>Initializes the rider at a starting plateau and assigns its first chairlift.</summary>
        public void Initialize(PlateauBehaviour startPlateau, ChairliftBehaviour initialLift)
        {
            currentPlateau = startPlateau;
            assignedLift = initialLift;
            rider.State = RiderState.Waiting;

            currentPlateau?.TryAddRider(rider);
        }

        private void Update()
        {
            switch (rider.State)
            {
                case RiderState.Waiting:
                    HandleWaiting();
                    break;
                case RiderState.LiftUp:
                    HandleLiftUp();
                    break;
                case RiderState.OnPlateau:
                    rider.State = RiderState.ChooseTrail;
                    break;
                case RiderState.ChooseTrail:
                    HandleChooseTrail();
                    break;
                case RiderState.SkiDown:
                    HandleSkiDown();
                    break;
            }
        }

        private void HandleWaiting()
        {
            if (assignedLift == null)
            {
                SetAngry();
                return;
            }

            // Lift dispatch is driven externally by ChairliftBehaviour; just wait.
        }

        private void HandleLiftUp()
        {
            if (assignedLift == null || assignedLift.SendsTo == null)
            {
                SetAngry();
                return;
            }

            Vector3 target = assignedLift.SendsTo.transform.position;
            transform.position = Vector3.MoveTowards(transform.position, target, rider.Speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, target) < ArrivalThreshold)
            {
                currentPlateau?.RemoveRider(rider);
                currentPlateau = assignedLift.SendsTo;
                currentPlateau.TryAddRider(rider);
                assignedLift = null;
                rider.State = RiderState.OnPlateau;
            }
        }

        private void HandleChooseTrail()
        {
            if (GameManager.Instance == null)
            {
                SetAngry();
                return;
            }

            TrailManager trailManager = FindFirstObjectByType<TrailManager>();
            if (trailManager == null)
            {
                SetAngry();
                return;
            }

            IReadOnlyList<TrailBehaviour> trails = trailManager.GetTrailsFrom(currentPlateau);
            List<TrailBehaviour> enabledTrails = new();

            foreach (var t in trails)
                if (t.IsEnabled) enabledTrails.Add(t);

            if (enabledTrails.Count == 0)
            {
                // No trail — check for available chairlift going down.
                TryFindChairlift();
                return;
            }

            currentTrail = GameManager.Instance.Rng.Pick(enabledTrails);
            trailProgress = 0f;
            rider.State = RiderState.SkiDown;
        }

        private void HandleSkiDown()
        {
            if (currentTrail == null)
            {
                rider.State = RiderState.ChooseTrail;
                return;
            }

            float travelSpeed = (rider.Speed * currentTrail.SpeedMultiplier) / Mathf.Max(currentTrail.Length, 1f);
            trailProgress = Mathf.Clamp01(trailProgress + travelSpeed * Time.deltaTime);
            transform.position = currentTrail.GetPositionAt(trailProgress);

            if (trailProgress >= 1f)
            {
                currentPlateau?.RemoveRider(rider);
                currentPlateau = currentTrail.LowerPlateau;
                currentPlateau?.TryAddRider(rider);
                currentTrail = null;
                rider.State = RiderState.Waiting;

                // Look for a chairlift to take back up.
                TryFindChairlift();
            }
        }

        private void TryFindChairlift()
        {
            if (currentPlateau == null)
            {
                SetAngry();
                return;
            }

            foreach (var lift in currentPlateau.Data.PlacedChairlifts)
            {
                if (lift.TryEnqueue(rider))
                {
                    assignedLift = lift;
                    rider.State = RiderState.Waiting;
                    return;
                }
            }

            SetAngry();
        }

        private void SetAngry()
        {
            rider.State = RiderState.Angry;
            SatisfactionManager.Instance?.RegisterAngryRider(rider);
        }

        /// <summary>Called externally (e.g. by ChairliftBehaviour.Dispatch) to begin the lift ride.</summary>
        public void StartLiftRide(ChairliftBehaviour lift)
        {
            assignedLift = lift;
            rider.State = RiderState.LiftUp;
        }
    }
}
