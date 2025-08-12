using UnityEngine;

public class EnergyEnemy : Enemy
{
    [SerializeField] private GameObject enermyOject;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (player == null)
            {
                return;
            }
            player.TakeDamage(enterDamage);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (player == null)
            {
                return;
            }
            player.TakeDamage(stayDamage);
        }
    }

    protected override void Die()
    {
        if (enermyOject!=null)
        {
            GameObject energy = Instantiate(enermyOject, transform.position, Quaternion.identity);
            Destroy(energy,7f);
        }
        base.Die();
    }
}
