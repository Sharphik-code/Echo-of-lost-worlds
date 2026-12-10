using UnityEngine;

public interface ICharacterController
{
    void SetForcedFacingDirection(Vector2 direction);
    void ClearForcedFacing();
    void LockMovement(bool locked);
    void SetLastMovementDirection(Vector2 direction);
}