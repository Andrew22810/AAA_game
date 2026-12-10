using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class AmmoPickup : MonoBehaviour
{
    [SerializeField, Min(1)]
    private int ammoAmount = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerAttack playerAttack =
            other.GetComponent<PlayerAttack>();

        if (playerAttack == null)
        {
            playerAttack =
                other.GetComponentInParent<PlayerAttack>();
        }

        if (playerAttack == null)
        {
            return;
        }

        playerAttack.AddAmmo(ammoAmount);

        Destroy(gameObject);
    }

    private void OnValidate()
    {
        ammoAmount = Mathf.Max(1, ammoAmount);
    }
}