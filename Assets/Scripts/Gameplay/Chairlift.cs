using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DownhillDilemma.Data;

namespace DownhillDilemma.Gameplay
{
    /// <summary>
    /// A chairlift on a plateau that moves riders uphill.
    /// Default dispatch: highest excitement first.
    /// With SecurityGuard attachment: FIFO.
    /// </summary>
    public class Chairlift : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private float rideTime = 5f;
        [SerializeField] private int baseComfortableCapacity = 5;

        public Plateau homePlateau;
        public Chairlift sendsTo;     // one outgoing (uphill)
        public Chairlift receivesFrom; // one incoming (from below)
        public AttachmentSlot attachmentSlot = new();

        public List<Rider> waitingRiders = new();
        private float _dispatchTimer;
        private float _dispatchInterval = 2f;

        // --- Visuals ---
        private Transform _gondola;
        private Vector3 _bottomPos;
        private Vector3 _topPos;
        private float _gondolaT;
        private bool _gondolaGoingUp = true;

        public int ComfortableCapacity
        {
            get
            {
                if (!attachmentSlot.IsEmpty && attachmentSlot.Current.id == AttachmentId.DoubleChair)
                    return attachmentSlot.Current.effectValue2; // 10
                return baseComfortableCapacity; // 5
            }
        }

        public bool IsFIFO => !attachmentSlot.IsEmpty && attachmentSlot.Current.id == AttachmentId.SecurityGuard;
        public bool HasHeatedSeats => !attachmentSlot.IsEmpty && attachmentSlot.Current.id == AttachmentId.HeatedSeats;
        public float HeatedSeatsDrain => HasHeatedSeats ? attachmentSlot.Current.effectValue1 : 0f;
        public float RideTime => rideTime;

        private void Start()
        {
            // Simple gondola visual
            _gondola = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            _gondola.name = "Gondola";
            _gondola.SetParent(transform);
            _gondola.localScale = new Vector3(0.8f, 0.5f, 0.8f);
            Destroy(_gondola.GetComponent<Collider>());

            _bottomPos = transform.position + Vector3.up * 1f;
            if (sendsTo != null && sendsTo.homePlateau != null)
                _topPos = sendsTo.homePlateau.transform.position + Vector3.up * 1f;
            else
                _topPos = _bottomPos + Vector3.up * 10f;

            _gondola.position = _bottomPos;
        }

        private void Update()
        {
            UpdateGondola();
            UpdateDispatch();
        }

        private void UpdateGondola()
        {
            if (_gondola == null) return;
            float speed = 0.2f;
            _gondolaT += (_gondolaGoingUp ? speed : -speed) * Time.deltaTime;
            if (_gondolaT >= 1f) { _gondolaT = 1f; _gondolaGoingUp = false; }
            if (_gondolaT <= 0f) { _gondolaT = 0f; _gondolaGoingUp = true; }
            _gondola.position = Vector3.Lerp(_bottomPos, _topPos, _gondolaT);
        }

        private void UpdateDispatch()
        {
            if (waitingRiders.Count == 0 || sendsTo == null) return;

            _dispatchTimer += Time.deltaTime;
            if (_dispatchTimer < _dispatchInterval) return;
            _dispatchTimer = 0f;

            Rider next = PickNextRider();
            if (next == null) return;

            waitingRiders.Remove(next);
            next.BeginLiftRide(this);
        }

        private Rider PickNextRider()
        {
            if (waitingRiders.Count == 0) return null;

            if (IsFIFO)
                return waitingRiders[0]; // first in line

            // Default: highest excitement
            return waitingRiders.OrderByDescending(r => r.Excitement).First();
        }

        public void AddRider(Rider rider)
        {
            waitingRiders.Add(rider);
        }

        public int ExcessRiderCount => Mathf.Max(0, waitingRiders.Count - ComfortableCapacity);
    }
}

