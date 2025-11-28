using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float hitPoints = 100f;
    [SerializeField] CapsuleCollider capsuleCollider;
    [SerializeField] AudioManager audioManager;

    bool isDead = false;

    public bool IsDead()
    {
        return isDead;
    }

    public void TakeDamage(float damage)
    {
        BroadcastMessage("OnDamageTaken");
        hitPoints -= damage;

        if(hitPoints <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if(isDead) return;
        isDead = true;
        GetComponent<Animator>().SetTrigger("died");
        audioManager.Play("Body Falling");
        capsuleCollider.enabled = false;

        audioManager.Mute("Idle");
        audioManager.Mute("Attack");
        audioManager.Mute("Growling");
        audioManager.Mute("Hurt");
    }
}
