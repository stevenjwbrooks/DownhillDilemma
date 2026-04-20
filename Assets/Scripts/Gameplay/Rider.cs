using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;
using DownhillDilemma.Core;

namespace DownhillDilemma.Gameplay
{
    public enum RiderState
    {
        WaitingAtChairlift,
        RidingLift,
        OnPlateau,
        InLookout,
        InLodge,
        SkiingDown,
        InHalfPipe,
        Angry,
        Exiting // reached bottom, leaving mountain
    }

    /// <summary>
    /// A rider (capsule) that circulates the mountain.
    /// Excitement grows passively; speed = base + excitement bonus.
    /// </summary>
    public class Rider : MonoBehaviour
    {
        [Header("Stats")]
        public float Excitement;
        public float BaseSpeed = 2f;
        public float ExcitementGrowthRate = 0.5f; // per second

        public float Speed => BaseSpeed + Excitement * 0.5f;
        public RiderState State { get; private set; } = RiderState.WaitingAtChairlift;
        public bool IsAngry => State == RiderState.Angry;

        // Current references
        private Chairlift _currentLift;
        private Trail _currentTrail;
        private Plateau _currentPlateau;
        private float _splineProgress;
        private float _liftTimer;
        private Renderer _renderer;
        private SeededRandom _rng;

        private static readonly Color NormalColor = new Color(0.3f, 0.6f, 1f);
        private static readonly Color AngryColor = Color.red;
        private static readonly Color ExcitedColor = Color.yellow;

        public void Initialize(SeededRandom rng)
        {
            _rng = rng;
            _renderer = GetComponent<Renderer>();
            UpdateVisual();
        }

        private void Update()
        {
            // Passive excitement growth (except when in drain states)
            if (State != RiderState.InLookout && State != RiderState.InHalfPipe &&
                State != RiderState.RidingLift && State != RiderState.Angry)
            {
                Excitement += ExcitementGrowthRate * Time.deltaTime;
            }

            switch (State)
            {
                case RiderState.RidingLift:
                    UpdateLiftRide();
                    break;
                case RiderState.SkiingDown:
                    UpdateSkiing();
                    break;
                case RiderState.InHalfPipe:
                    UpdateHalfPipe();
                    break;
                case RiderState.InLookout:
                    UpdateLookout();
                    break;
            }

            UpdateVisual();
        }

        // ===== State Transitions =====

        public void BeginWaitingAt(Chairlift lift)
        {
            State = RiderState.WaitingAtChairlift;
            _currentLift = lift;
            lift.AddRider(this);
            transform.position = lift.transform.position + Vector3.right * (lift.waitingRiders.Count * 0.6f);
        }

        public void BeginLiftRide(Chairlift lift)
        {
            State = RiderState.RidingLift;
            _currentLift = lift;
            _liftTimer = 0f;
        }

        private void UpdateLiftRide()
        {
            _liftTimer += Time.deltaTime;

            // Heated seats drain
            if (_currentLift.HasHeatedSeats)
            {
                Excitement = Mathf.Max(0, Excitement - _currentLift.HeatedSeatsDrain * Time.deltaTime);
            }

            // Lerp position
            float t = Mathf.Clamp01(_liftTimer / _currentLift.RideTime);
            Vector3 from = _currentLift.homePlateau.transform.position + Vector3.up;
            Vector3 to = _currentLift.sendsTo.homePlateau.transform.position + Vector3.up;
            transform.position = Vector3.Lerp(from, to, t);

            if (_liftTimer >= _currentLift.RideTime)
            {
                ArrivedAtPlateau(_currentLift.sendsTo.homePlateau);
            }
        }

        public void ArrivedAtPlateau(Plateau plateau)
        {
            _currentPlateau = plateau;
            State = RiderState.OnPlateau;
            transform.position = plateau.transform.position + Vector3.up * 1.5f;

            // Try scenic lookout
            if (plateau.HasScenicLookout && plateau.lookoutRiders.Count < plateau.LookoutCapacity)
            {
                EnterLookout(plateau);
                return;
            }
            // Swap chance if lookout is full
            if (plateau.HasScenicLookout && plateau.lookoutRiders.Count >= plateau.LookoutCapacity && _rng.Chance(0.3f))
            {
                // Swap with a random lookout rider
                int idx = _rng.Next(plateau.lookoutRiders.Count);
                var swapped = plateau.lookoutRiders[idx];
                plateau.lookoutRiders[idx] = this;
                State = RiderState.InLookout;
                swapped.ArrivedAtPlateau(plateau); // displaced rider re-evaluates
                return;
            }

            DecideNextAction();
        }

        private void DecideNextAction()
        {
            var trails = TrailManager.Instance.GetEnabledTrailsFrom(_currentPlateau);

            if (trails.Count > 0)
            {
                // Pick a random trail
                var trail = trails[_rng.Next(trails.Count)];
                BeginSkiing(trail);
                return;
            }

            // No trails — try chairlift on this plateau
            if (_currentPlateau.chairlift != null && _currentPlateau.chairlift.sendsTo != null)
            {
                BeginWaitingAt(_currentPlateau.chairlift);
                return;
            }

            // Try lodge buffer
            if (_currentPlateau.HasLodge && _currentPlateau.lodgeRiders.Count < _currentPlateau.ComfortableIdleCapacity)
            {
                State = RiderState.InLodge;
                _currentPlateau.lodgeRiders.Add(this);
                return;
            }

            // Nowhere to go — angry
            BecomeAngry();
        }

        private void BecomeAngry()
        {
            State = RiderState.Angry;
        }

        // ===== Skiing =====

        private void BeginSkiing(Trail trail)
        {
            State = RiderState.SkiingDown;
            _currentTrail = trail;
            _splineProgress = 0f;
        }

        private void UpdateSkiing()
        {
            if (_currentTrail == null || _currentTrail.splineContainer == null) return;
            var spline = _currentTrail.splineContainer.Spline;

            float speed = Speed * _currentTrail.SpeedMultiplier;
            float splineLength = spline.GetLength();
            _splineProgress += (speed / splineLength) * Time.deltaTime;

            // Check for half-pipe at midpoint
            if (_currentTrail.HasHalfPipe && _splineProgress >= 0.5f && _splineProgress < 0.55f &&
                _currentTrail.halfPipeRiders.Count < _currentTrail.HalfPipeCapacity && Excitement > 0.5f)
            {
                EnterHalfPipe(_currentTrail);
                return;
            }

            if (_splineProgress >= 1f)
            {
                // Arrived at lower plateau
                ArrivedAtPlateau(_currentTrail.lowerPlateau);
                _currentTrail = null;
                return;
            }

            Vector3 pos = SplineUtility.EvaluatePosition(spline, _splineProgress);
            transform.position = pos + Vector3.up * 0.5f;
        }

        // ===== Half-Pipe =====

        private void EnterHalfPipe(Trail trail)
        {
            State = RiderState.InHalfPipe;
            _currentTrail = trail;
            trail.halfPipeRiders.Add(this);
        }

        private void UpdateHalfPipe()
        {
            if (_currentTrail == null) return;
            Excitement = Mathf.Max(0, Excitement - _currentTrail.HalfPipeExcitementDrain * Time.deltaTime);
            if (Excitement <= 0.1f)
            {
                _currentTrail.halfPipeRiders.Remove(this);
                // Continue skiing from midpoint
                _splineProgress = 0.55f;
                State = RiderState.SkiingDown;
            }
        }

        // ===== Lookout =====

        private void EnterLookout(Plateau plateau)
        {
            State = RiderState.InLookout;
            plateau.lookoutRiders.Add(this);
            _currentPlateau = plateau;
        }

        private void UpdateLookout()
        {
            if (_currentPlateau == null) return;
            float drain = _currentPlateau.attachmentSlot.Current?.effectValue1 ?? 1f;
            Excitement = Mathf.Max(0, Excitement - drain * Time.deltaTime);
            if (Excitement <= 0.1f)
            {
                _currentPlateau.lookoutRiders.Remove(this);
                State = RiderState.OnPlateau;
                DecideNextAction();
            }
        }

        // ===== Visual =====

        private void UpdateVisual()
        {
            if (_renderer == null) return;
            if (IsAngry)
                _renderer.material.color = AngryColor;
            else if (Excitement > 5f)
                _renderer.material.color = ExcitedColor;
            else
                _renderer.material.color = NormalColor;
        }

        private void OnDestroy()
        {
            // Clean up from any lists
            _currentLift?.waitingRiders.Remove(this);
            _currentTrail?.halfPipeRiders.Remove(this);
            _currentPlateau?.lookoutRiders.Remove(this);
            _currentPlateau?.lodgeRiders.Remove(this);
            _currentPlateau?.idleRiders.Remove(this);
        }
    }
}

