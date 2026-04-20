using UnityEngine;
using DownhillDilemma.Data;

namespace DownhillDilemma.Game
{
    /// <summary>Represents the current state of a rider's AI state machine.</summary>
    public enum RiderState
    {
        Waiting,
        LiftUp,
        OnPlateau,
        ChooseTrail,
        SkiDown,
        Angry
    }

    /// <summary>
    /// MonoBehaviour on a Capsule primitive representing a ski resort rider.
    /// Excitement grows passively per second; color reflects state.
    /// </summary>
    [RequireComponent(typeof(MeshRenderer))]
    public class RiderBehaviour : MonoBehaviour
    {
        private const float ExcitementGrowthRate = 0.1f;
        private const float MaxExcitement = 1f;

        public float Excitement;
        public float Speed = 5f;
        public RiderState State;
        public CosmeticDefinition ActiveSkin;

        private MeshRenderer meshRenderer;

        private void Awake()
        {
            meshRenderer = GetComponent<MeshRenderer>();
        }

        private void Update()
        {
            if (State != RiderState.Angry)
            {
                Excitement = Mathf.Min(Excitement + ExcitementGrowthRate * Time.deltaTime, MaxExcitement);
            }

            UpdateColor();
        }

        private void UpdateColor()
        {
            if (meshRenderer == null) return;

            Color color = State switch
            {
                RiderState.SkiDown => Color.cyan,
                RiderState.Angry => Color.red,
                _ => Color.white
            };

            meshRenderer.material.color = color;
        }
    }
}
