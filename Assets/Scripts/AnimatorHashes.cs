using System.Collections.Generic;
using UnityEngine;

public static class AnimatorHashes
{
    public enum AnimParam
    {
        IsRunning,
        IsJumping,
        IsClimbing,
        ClimbSpeed,
        IsDead,
        Attack
    }

    private static readonly Dictionary<AnimParam, int> _hashes = new()
    {
        { AnimParam.IsRunning, Animator.StringToHash("isRunning") },
        { AnimParam.IsJumping, Animator.StringToHash("isJumping") },
        { AnimParam.IsClimbing, Animator.StringToHash("isClimbing") },
        { AnimParam.ClimbSpeed, Animator.StringToHash("climbSpeed") },
        { AnimParam.IsDead, Animator.StringToHash("isDead") },
        { AnimParam.Attack, Animator.StringToHash("attack") }
    };

    public static int Get(AnimParam param)
    {
        return _hashes[param];
    }
}
