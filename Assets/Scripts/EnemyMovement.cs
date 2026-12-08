using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField]
    private Transform target;

    [SerializeField, Min(0f)]
    private float moveSpeed = 2f;

    private void Update()
    {
        if (target == null)
        {
            return;
        }

        Vector2 direction = (
            (Vector2)target.position - (Vector2)transform.position
        ).normalized;

        transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
