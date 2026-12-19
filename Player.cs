using UnityEngine;

public class Player : MonoBehaviour
{
    private int health = 100;

    private int coins = 0;

    public void TakeDamage(int damage)
    {
        health -= damage;
        print("Здоровье игрока:" + health);
    }

    public void CollectCoins()
    {
        coins++;
        print("Собранные монеты: " + coins);
    }
}
