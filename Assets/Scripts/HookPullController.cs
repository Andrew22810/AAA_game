using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class HookPullController : MonoBehaviour
{
    [SerializeField, Min(0f)]
    private float stopDistance = 0.5f;

    [SerializeField, Min(0f)]
    private float stunDuration = 1f;

    private PlayerController _playerController;
    private Transform _hookZombie;

    private void Awake()
    {
        _playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (_hookZombie == null)
        {
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            _hookZombie.position
        );

        if (distance <= stopDistance)
        {
            Transform reachedZombie = _hookZombie;
            _hookZombie = null;

            _playerController.FinishPull(stunDuration);

            HookZombieAttack hookAttack =
                reachedZombie.GetComponent<HookZombieAttack>();

            if (hookAttack != null)
            {
                hookAttack.OnPlayerPulled();
            }
        }
    }

    public void StartPull(Transform hookZombie)
    {
        if (hookZombie == null || _playerController == null)
        {
            return;
        }

        _hookZombie = hookZombie;
        _playerController.PullTo(hookZombie);
    }
}
