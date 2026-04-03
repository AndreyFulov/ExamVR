using UnityEngine;

public class MeleeTower : MonoBehaviour
{
    public float range = 2f;
    public float damage = 10f;

    void Update()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, range);

        foreach (var h in hits)
        {
            if (h.CompareTag("Enemy"))
            {
                h.GetComponent<Enemy>().TakeDamage(damage * Time.deltaTime);
            }
        }
    }
}