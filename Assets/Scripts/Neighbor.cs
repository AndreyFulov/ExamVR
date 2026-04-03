using UnityEngine;

public class Neighbor : MonoBehaviour
{
    public float hp = 100f;

    public void TakeDamage(float dmg)
    {
        hp -= dmg;

        if (hp <= 0)
        {
            GameManager.Instance.GameOver();
        }
    }
}