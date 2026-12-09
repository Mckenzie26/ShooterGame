using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

//public class PlayerHealth : MonoBehaviour
//{
//    // How much damage the player can take before it dies.
//    [SerializeField] float hitPoints = 100f;

//    public void TakeDamage(float damage)
//    {
//        hitPoints -= damage;

//        if(hitPoints <= damage)
//        {
//            print("Player died");
//            SceneManager.LoadScene(2);
//        }
//    }

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] AudioSource takeDamage;
    public int health = 3;
    public int maxHealth = 3;

  
    public void TakeDamage(float damage)
    {
        health -= Mathf.CeilToInt(damage);
        Debug.Log("Current health: " + health);
        takeDamage.Play();

        if (health <= 0)
        {
            print("Player died");
            StartCoroutine(DeathDelay());
        }

    }
    IEnumerator DeathDelay()
    {
        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene(2);
    }
}

