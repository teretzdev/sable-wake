using BardTreeLtd.CivilAiSystem.Agent;
using BardTreeLtd.Shared.Utils.Base.Unity;
using System.Collections.Generic;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Mount
{
    public interface IMountService : IMonoBehaviour
    {
        bool HasSpace();

        /// <summary>The first seat nobody is sitting in, or null when there is none.</summary>
        /// <remarks>
        /// Ignores reservations, so it answers "is anything physically free" rather than
        /// "may this agent have one". Prefer ReserveSeatFor when picking a seat to walk to.
        /// </remarks>
        ISeatService GetFreeSeat();

        /// <summary>The seat <paramref name="agent"/> already holds or occupies, if any.</summary>
        ISeatService GetSeatFor(IAgentService agent);

        /// <summary>
        /// Claims a seat for <paramref name="agent"/> and returns it, or null when the mount
        /// is full. Returns the agent's existing seat unchanged.
        /// </summary>
        /// <remarks>
        /// The first free control point wins; failing that, the seat with the nearest approach
        /// point. A mount nobody is driving is worth a longer walk to avoid.
        /// </remarks>
        ISeatService ReserveSeatFor(IAgentService agent);

        List<ISeatService> GetSeats();

        bool AddSeat(ISeatService seat);

        bool RemoveSeat(ISeatService seat);

        Transform GetMount();

        void SetMount(Transform mount);

        void RecalculateSeats();

    }
}
