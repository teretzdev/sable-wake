using System.Collections.Generic;

namespace BardTreeLtd.Player
{
    // Arbitrates who owns the hardware cursor. The first-person controller hides and locks it for
    // gameplay, but anything that needs a usable pointer -- a conversation showing clickable
    // options, a menu -- pushes a claim here and the controller stands down until it is popped.
    //
    // This exists because the alternative is two systems writing Cursor every frame and whichever
    // ran last winning. That is not hypothetical: the sample controller this package replaces
    // re-locked the cursor on any left click, which silently defeated the dialogue cursor policy
    // the moment a player clicked a dialogue option.
    //
    // Static because the cursor itself is process-global; a per-scene owner would not model it
    // honestly. Push/Pop keyed by owner mirrors ConversationOverrideService, so overlapping owners
    // compose instead of clobbering each other.
    public static class PlayerCursorSuppression
    {
        static readonly List<object> owners = new List<object>();

        public static bool IsSuppressed => owners.Count > 0;

        public static int Count => owners.Count;

        public static void Push(object owner)
        {
            if (owner == null || Contains(owner))
                return;

            owners.Add(owner);
        }

        public static void Pop(object owner)
        {
            if (owner == null)
                return;

            for (var i = 0; i < owners.Count; i++)
            {
                if (ReferenceEquals(owners[i], owner))
                {
                    owners.RemoveAt(i);
                    return;
                }
            }
        }

        // Teardown hatch. Static state outlives a scene load and a test, so anything that can leave
        // a claim behind needs a way to wipe the slate.
        public static void Clear()
        {
            owners.Clear();
        }

        static bool Contains(object owner)
        {
            for (var i = 0; i < owners.Count; i++)
            {
                if (ReferenceEquals(owners[i], owner))
                    return true;
            }

            return false;
        }
    }
}
