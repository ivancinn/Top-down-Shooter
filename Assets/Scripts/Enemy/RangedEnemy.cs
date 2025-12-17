using UnityEngine;

public class RangedEnemy : MonoBehaviour
{
    public Transform target;
    public float speed = 3f;
    public float rotateSpeed = 0.0025f;
    private  Rigidbody2D rb;
    public float distanceToShoot = 5f;
    public float distanceToStop = 3f;
    public GameObject bulletPrefab;

    public float fireRate;
    public Transform firingPoint;
    private float timeToFire;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
    }

    //Enemigo
    private void Update()
    {
       if (!target)
        {
            GetTarget();
        } else
        {
            RotateTowardsTarget();
        }

       if (target != null && Vector2.Distance(target.position, transform.position) <= distanceToStop)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (timeToFire <= 0f)
        {
            Instantiate(bulletPrefab, firingPoint.position, firingPoint.rotation);
            Debug.Log("Shoot");
            timeToFire = fireRate;
        } else
        {
            timeToFire -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        if (target != null)
        {
            if (Vector2.Distance(target.position, transform.position) >= distanceToStop)
            {
                rb.linearVelocity = transform.up * speed;
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
       
        
    } 



    //rotacion del enemigo Hacia el jugador(target)
    private void RotateTowardsTarget()
    {
        Vector2 targetDirection = target.position - transform.position;
        //el enemigo esta mirando para arriba y esta linea es para que mire para abajo
        float angle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg - 90f;
        Quaternion q = Quaternion.Euler(new Vector3(0, 0, angle));
        //para que tome tiempo entre enemigos (targets)
        transform.localRotation = Quaternion.Slerp(transform.localRotation, q,
            rotateSpeed);
    }


    //para que el enemigo encuentre al jugador
    private void GetTarget()
    {
        if (GameObject.FindGameObjectWithTag("Player"))
        {
            target = GameObject.FindGameObjectWithTag("Player").transform;
        }
        
    }


    //destruir enemigo
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            LevelManager.manager.GameOver();
            Destroy(other.gameObject);
            target = null;
        } else if (other.gameObject.CompareTag("Bullet"))
        {
            LevelManager.manager.IncreaseScore(3);
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
