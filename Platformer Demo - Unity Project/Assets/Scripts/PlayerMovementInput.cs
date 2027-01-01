using UnityEngine;

// Handles PlayerMovement input
partial class PlayerMovement
{
  void UpdateInput(){
    _jumpPressed = false;

    _moveInput.x = Input.GetAxisRaw("Horizontal");
    _moveInput.y = Input.GetAxisRaw("Vertical");

    if (_moveInput.x != 0)
      CheckDirectionToFace(_moveInput.x > 0);

    if(Input.GetKeyDown(KeyCode.Space) ||
       Input.GetKeyDown(KeyCode.C) ||
       Input.GetKeyDown(KeyCode.J) ||
       Input.GetKeyDown(KeyCode.JoystickButton0))
      OnJumpInput();

    if(Input.GetKeyUp(KeyCode.Space) ||
       Input.GetKeyUp(KeyCode.C) ||
       Input.GetKeyUp(KeyCode.J) ||
       Input.GetKeyUp(KeyCode.JoystickButton0))
      OnJumpUpInput();

    if(Input.GetKeyDown(KeyCode.X) ||
       Input.GetKeyDown(KeyCode.LeftShift) ||
       Input.GetKeyDown(KeyCode.K) ||
       Input.GetKeyDown(KeyCode.JoystickButton2))
      OnDashInput();
  }

  public void CheckDirectionToFace(bool isMovingRight){
    if(isMovingRight != IsFacingRight)
      Turn();
  }

  public void OnJumpInput(){
    _jumpPressed = true;
  }

  public void OnJumpUpInput(){
    if (CanJumpCut() || CanWallJumpCut())
      _isJumpCut = true;
  }

  public void OnDashInput(){
    LastPressedDashTime = Data.dashInputBufferTime;
  }

  private void Turn(){
    // Flip the player along the x axis, 
    Vector3 scale = transform.localScale; 
    scale.x *= -1;
    transform.localScale = scale;

    IsFacingRight = !IsFacingRight;
  }

  private bool CanJumpCut(){
    return IsJumping && RB.linearVelocity.y > 0;
  }

  private bool CanWallJumpCut(){
    return IsWallJumping && RB.linearVelocity.y > 0;
  }
}
