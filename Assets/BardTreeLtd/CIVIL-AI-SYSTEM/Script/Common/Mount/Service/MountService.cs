using BardTreeLtd.CivilAiSystem.Agent;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Common.Mount
{
    public class MountService : MonoBehaviour, IMountService
    {
        [SerializeField] List<ISeatService> seatServices;
        [SerializeField] IMountData data = new MountData();

        public bool HasSpace()
        {
            return GetSeatsOrSetup().Any(seat => seat != null && !seat.InUse() && seat.ReservedBy() == null);
        }

        public ISeatService GetFreeSeat()
        {
            // FirstOrDefault, not First: a full mount is an ordinary state -- every seat taken
            // -- and callers check for null. First threw out of the action tick instead, which
            // took the agent down rather than sending it to look elsewhere.
            return GetSeatsOrSetup().FirstOrDefault(seat => seat != null && !seat.InUse());
        }

        public ISeatService GetSeatFor(IAgentService agent)
        {
            if (agent == null)
                return null;

            // Reserved by this agent, or already sat in by it -- IsAvailableTo answers true for
            // the occupant of a seat, so pairing it with InUse identifies the sitter.
            return GetSeatsOrSetup().FirstOrDefault(
                seat => seat != null
                    && (ReferenceEquals(seat.ReservedBy(), agent) || (seat.InUse() && seat.IsAvailableTo(agent)))
            );
        }

        public ISeatService ReserveSeatFor(IAgentService agent)
        {
            if (agent == null)
                return null;

            var held = GetSeatFor(agent);

            if (held != null)
                return held;

            var seats = GetSeatsOrSetup();

            // A free control point wins outright, however far away it is: a mount with nobody
            // at the controls goes nowhere, so filling the driving seat is worth a longer walk
            // than taking the nearest bench space and stranding the cart.
            var chosen = FirstAvailableControlPoint(agent, seats) ?? NearestAvailable(agent, seats);

            return chosen != null && chosen.Reserve(agent) ? chosen : null;
        }

        /// <summary>In authored order, so the same seat is the driver's every time.</summary>
        static ISeatService FirstAvailableControlPoint(IAgentService agent, List<ISeatService> seats)
        {
            foreach (var seat in seats)
            {
                if (seat != null && seat.IsControlSeat() && seat.IsAvailableTo(agent))
                    return seat;
            }

            return null;
        }

        /// <summary>
        /// Nearest by the point the agent will actually walk to, not by seat position.
        /// </summary>
        /// <remarks>
        /// On a cart the seats sit together while their mount locations are spread down its
        /// sides, and the walk is what the agent pays for.
        /// </remarks>
        static ISeatService NearestAvailable(IAgentService agent, List<ISeatService> seats)
        {
            ISeatService closest = null;
            var closestDistance = 0f;

            foreach (var seat in seats)
            {
                if (seat == null || !seat.IsAvailableTo(agent))
                    continue;

                var distance = Vector3.Distance(agent.transform.position, seat.GetApproachPosition());

                if (closest == null || distance < closestDistance)
                {
                    closest = seat;
                    closestDistance = distance;
                }
            }

            return closest;
        }

        public bool AddSeat(ISeatService seat)
        {
            // Through the accessor: the backing list is built lazily, so adding to a mount
            // nobody had asked for the seats of yet dereferenced null.
            var seats = GetSeatsOrSetup();

            if(seats.Contains(seat))
                return false;

            seats.Add(seat);
            return true;
        }

        public bool RemoveSeat(ISeatService seat)
        {
            var seats = GetSeatsOrSetup();

            if (!seats.Contains(seat))
                return false;

            return seats.Remove(seat);
        }

        public List<ISeatService> GetSeats()
        {
            return GetSeatsOrSetup();
        }

        private List<ISeatService> GetSeatsOrSetup()
        {
            if (seatServices == null)
            {
                seatServices = new List<ISeatService>(gameObject.GetComponentsInChildren<ISeatService>());
            }

            return seatServices;
        }

        public Transform GetMount()
        {
            if (data.GetMountTransform() == null)
                return transform;

            return data.GetMountTransform();
        }

        public void SetMount(Transform mount)
        {
            data.SetMountTransform(mount);
        }

        public void RecalculateSeats()
        {
            seatServices = new List<ISeatService>(gameObject.GetComponentsInChildren<ISeatService>());
        }
    }
}
