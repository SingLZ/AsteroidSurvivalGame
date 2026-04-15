using UnityEngine;
using System.Collections;
public abstract class Ship : MonoBehaviour
{
    protected Rigidbody2D rigidBody;
    protected SpriteRenderer spriteRenderer;
    public int health;
    [SerializeField]protected float moveSpeed, shootForce, reloadTime;
    [SerializeField]protected float friction;
    protected Vector2 moveDirection;
    protected bool canShoot = true;

    public Bullet bullet;
    public string opponentTag; 

    private Coroutine flashCoroutine; 
    void Start(){
    spriteRenderer = GetComponent<SpriteRenderer>();
    rigidBody = GetComponent<Rigidbody2D>();
    CustomStart();
    }
    abstract protected void CustomStart();
    abstract protected void Move();
    void FixedUpdate(){Move();}

    protected IEnumerator Shoot(Vector3 shootDirection,float shootForce){
    Bullet newBullet = Instantiate(bullet,transform.position,Quaternion.identity);
    newBullet.setTarget(opponentTag,shootDirection,shootForce);
    canShoot = false;
    yield return new WaitForSeconds(reloadTime);
    canShoot = true;
    }

    public void takeDamage(){
    health = health - 1;
    if (spriteRenderer != null)
    {
       if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        flashCoroutine = StartCoroutine(FlashDamage());
    }

    if(health <= 0)
    {
        if (this is PlayerShip && GameStateManager.Instance != null)
        {
            GameStateManager.Instance.TriggerGameOver();
            gameObject.SetActive(false);
            return;
        }

        Destroy(gameObject);
    }
}

private IEnumerator FlashDamage()
{
    spriteRenderer.color = Color.red;
    yield return new WaitForSeconds(0.1f);
    spriteRenderer.color = Color.white;
    flashCoroutine = null;
}

}