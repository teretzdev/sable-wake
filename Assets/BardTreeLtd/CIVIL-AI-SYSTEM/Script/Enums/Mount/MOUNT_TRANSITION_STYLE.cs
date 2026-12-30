namespace BardTreeLtd.CivilAiSystem.Common.Mount
{
    /// <summary>
    /// How an agent travels between its mount location and its seat while the mount or
    /// dismount animation plays.
    /// </summary>
    /// <remarks>
    /// Which one is right depends on the clip. A mocap transition such as
    /// "Stand_Trans_SitChair" carries the movement as root motion on XZ; when the animator has
    /// Apply Root Motion off -- as a nav-mesh-driven agent generally must -- that displacement
    /// is discarded and the agent performs the whole sit on the spot. BLEND puts the movement
    /// back. SNAP suits a clip authored in place.
    ///
    /// Append only. These serialize as ints into every authored seat, so inserting a member
    /// above an existing one silently re-maps them. ROOT_MOTION is the intended next entry,
    /// for a rig that does apply root motion: it would leave the transform alone for the
    /// duration and lean on the placement each transition already ends with.
    /// </remarks>
    public enum MOUNT_TRANSITION_STYLE
    {
        BLEND,
        SNAP,
        /// <summary>
        /// Puts the agent in the seat before the mount clip plays, for a seat whose mount
        /// location leaves no room to perform the clip. Dismounting behaves as SNAP.
        /// </summary>
        SNAP_FIRST
    }
}
