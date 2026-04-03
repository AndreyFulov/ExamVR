using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SocialPlatforms.Impl;

public class Enemy : MonoBehaviour
{
    public float hp = 10f;
    public float damage = 5f;

    private NavMeshAgent agent;
    private Transform target;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        target = GameManager.Instance.neighbor.transform;

        agent.SetDestination(target.position);
    }

    public void TakeDamage(float dmg)
    {
        hp -= dmg;

        if (hp <= 0)
        {
            ScoreManager.Instance.AddScore(10);
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Neighbor"))
        {
            GameManager.Instance.DamageNeighbor(damage);
            Destroy(gameObject);
        }
    }
}