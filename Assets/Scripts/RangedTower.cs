using UnityEngine;

public class RangedTower : MonoBehaviour
{
    public float range = 10f;
    public float fireRate = 1f;

    public GameObject projectilePrefab;
    public Transform firePoint;

    private AudioSource source;

    float timer;
    void Start()
    {
        source = GetComponent<AudioSource>();
    }
    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            Shoot();
            timer = 1f / fireRate;
        }
    }

    void Shoot()
{
    Collider[] hits = Physics.OverlapSphere(transform.position, range);

    foreach (var h in hits)
    {

        if (h.CompareTag("Enemy"))
        {

            GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            proj.GetComponent<Projectile>().SetTarget(h.transform);
            source.Play();
            return;
        }
    }
}
}