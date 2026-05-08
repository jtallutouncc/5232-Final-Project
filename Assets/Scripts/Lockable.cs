using UnityEngine;

public interface ILockable
{
    bool IsAlive { get; }
    Transform LockOnPoint { get; }
}