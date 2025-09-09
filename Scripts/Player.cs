using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("player stats")]
    public int MaxHealth = 200;
    public int health = 200;
    public int level = 1;
    [Space]
    [Header("Ranged Settings")]
    public float fireCoolDown;
    public float fireRate;
    public int damage;
    public float bulletSpeed;
    public GameObject bulletPrefab;
    public AudioSource mageSFX;
    public Transform handPosition;

    private Collider rangeCollider;
    private Animator animator;
    private GameObject currentTarget;
    private List<GameObject> enemies = new List<GameObject>();

    void Start()
    {
        rangeCollider = GetComponent<SphereCollider>();
        animator = GetComponent<Animator>();
        mageSFX = GetComponent<AudioSource>();
    }



    void Update()
    {
        fireCoolDown -= Time.deltaTime;

        if (enemies.Count > 0)
        {
            //if the there're enemies in the range
            if (currentTarget == null)
            {
                //it checks if the currentTarget is dead and if there're enemies in range and eventually change the "currentTarget"
                enemies.Remove(currentTarget);
                currentTarget = enemies.Count > 0 ? enemies[0] : null;
            }

            if (!animator.GetBool("walk"))
            {
                if (currentTarget != null)
                {
                    Vector3 direction = currentTarget.transform.position - transform.position;
                    direction.y = 0;
                    if (direction != Vector3.zero)
                        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 2f);
                }

                if (fireCoolDown <= 0)
                {
                    if (enemies.Count > 0)
                    {
                        fireCoolDown = fireRate;
                        animator.SetTrigger("atk");
                    }
                }
            }


        }

    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            //if a enemy gets inside the towerRange it'll be added to "enemies" array
            enemies.Add(other.gameObject);
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (enemies.Contains(other.gameObject))
        {
            enemies.Remove(other.gameObject);
        }

        if (other.gameObject == currentTarget)
        {
            currentTarget = null;
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            //game over
        }
    }


    public void LevelUp()
    {
        level++;
        MaxHealth += 100;
        health = MaxHealth;

        fireRate -= 0.1f;
        bulletSpeed += 0.1f;
    }

    private void Attack()
    {
        if (currentTarget == null) return;
        var bullet = Instantiate(bulletPrefab);
        Bullet bulScript = bullet.GetComponent<Bullet>();
        bulScript.damage = damage;
        bulScript.speed = bulletSpeed;
        bulScript.target = currentTarget;

        Vector3 bulletPosition = handPosition.position;
        bullet.transform.position = bulletPosition;

        bulScript.Init();
        if (mageSFX != null) mageSFX.Play();


        /*
        if (currentTarget == null) return;
        var bullet = Instantiate(bulletPrefab);
        bullet.GetComponent<Bullet>().damage = damage;
        bullet.transform.position = transform.position;

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 direction = currentTarget.transform.position - transform.position;
            rb.velocity = direction * bulletSpeed;
        }
        Debug.Log("Attacking");
        animator.SetBool("atk",true);
        */
    }

   



    public void PlayAudio()
    {
        mageSFX.Play();
    }
}
