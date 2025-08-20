using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const string Horizontal = "Horizontal";
    private const string Vertical = "Vertical";

    public Vector3 PlayerInput { get; private set; }
    public float HorizontalInput => Input.GetAxis(Horizontal);
    public float VerticalInput => Input.GetAxis(Vertical);

    private void Update()
    {
        PlayerInput = new Vector3(HorizontalInput, 0, VerticalInput);
    }
}