using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    PlayerHealth target;

    [SerializeField] int damage = 1;

    void Start()
    {
        target = FindAnyObjectByType<PlayerHealth>();
    }

    public void AttackHitEvent()
    {
        if(target == null)
        {
            return;
        }

       // print("owch");
       target.TakeDamage(damage);

       target.GetComponent<DisplayDamage>().ShowDamageImpact();
    }
}
