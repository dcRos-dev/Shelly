using System;
using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage;
    public float speed;
    public GameObject target;
    public GameObject VFX_spawn;

    private float TimeToLive = 5;
    private Rigidbody rb;

    public void Init()
    {
        /*
        if (VFX_spawn != null)
        {
            var sparks = Instantiate(VFX_spawn, transform.position, Quaternion.identity);
            Destroy(sparks, 1f);
        }
        */
        rb = GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<Enemy>().TakeDamage(damage);
            StartCoroutine(DestroyCoroutine());
        }
    }


    private IEnumerator DestroyCoroutine()
    {
        if(VFX_spawn != null)
        {
            var sparks = Instantiate(VFX_spawn, transform.position, Quaternion.identity);
            Destroy(sparks, 1f);
        }
        Destroy(this.gameObject);
        yield return null;
    }



    private void Update()
    {
        TimeToLive -= Time.deltaTime;

        if (TimeToLive <= 0 || target == null)
        {
            Destroy(gameObject);
        }

        LookAtTarget();
        MoveTowardsTarget();
    }

    private void LookAtTarget()
    {
        if (target == null) return;
        Vector3 direction = (target.transform.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f); // smooth rotation
    }

    private void MoveTowardsTarget()
    {
        try
        {
            if (target == null) return;
            Vector3 direction = (target.transform.position - transform.position).normalized;
            rb.linearVelocity = direction * speed;
        }
        catch (Exception ex)
        {
            Debug.Log(ex);
            Destroy(this.gameObject);
        }

    }



}
