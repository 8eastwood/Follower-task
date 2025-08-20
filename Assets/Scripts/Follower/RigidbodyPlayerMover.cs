using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RigidbodyPlayerMover : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private float _stopDistance = 4f;
    [SerializeField] private float _moveSpeed = 5f;

    private void FixedUpdate()
    {
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        float distance = Vector3.Distance(transform.position, _player.transform.position);

        Vector3 desiredPosition = _player.transform.position +
                                  (transform.position - _player.transform.position).normalized * _stopDistance;

        if (distance > _stopDistance)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                desiredPosition,
                _moveSpeed * Time.deltaTime
            );
        }
        else if (distance < _stopDistance)
        {
            Vector3 retreat = (transform.position - _player.transform.position).normalized;
            transform.position += retreat * _moveSpeed * Time.deltaTime;
        }
    }
}