using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        player.CollectCoins();

        //Уничтожаем монетку после сбора
        Destroy(gameObject);
    }
}
