using System;

namespace BardTreeLtd.Shared.Agent
{
    // Pausing a PlayableGraph still writes its frozen pose every frame, so a lender must stop its graph outright
    // until the lease is disposed, then resume where it was. Disposing a lease twice does nothing.
    public interface IAnimationGraphOwner
    {
        IDisposable LendAnimator();
    }
}
