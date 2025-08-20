using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    public void Move(CharacterController characterController, InputReader inputReader, float speed)
    {
        if (characterController != null)
        {
            Vector3 playerVelocity = inputReader.PlayerInput * (Time.deltaTime * speed);

            if (characterController.isGrounded)
            {
                characterController.Move(playerVelocity + Physics.gravity);
            }
            else
            {
                characterController.Move(playerVelocity + Physics.gravity * Time.deltaTime);
            }
        }
    }
}