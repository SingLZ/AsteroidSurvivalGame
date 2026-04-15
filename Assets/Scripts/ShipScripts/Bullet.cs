using System.Collections;
using UnityEngine;
public class Bullet : MonoBehaviour
{
[SerializeField]private float LifeTime;
private string target;
protected Rigidbody2D rb;
protected float speed;

private bool hasHit;
void Start(){
}
public void setTarget(string name,Vector3 dir,float force){
    target = name;
    rb = GetComponent<Rigidbody2D>();
    speed=force;
    transform.up=dir;
    StartCoroutine(startCountdown());}
    public IEnumerator startCountdown(){
    yield return new WaitForSeconds(LifeTime);
    Destroy(this.gameObject);}
    void FixedUpdate(){
    rb.velocity = transform.up*speed;
    }



void OnTriggerEnter2D(Collider2D other){
    if(other.tag == target){
    other.GetComponent<Ship>().takeDamage();
    Destroy(this.gameObject);}

    if (other.CompareTag("Obstacle"))
    {
        hasHit = true;

        Asteroid asteroid = other.GetComponent<Asteroid>();
        if (asteroid != null)
        {
            asteroid.TakeDamage();
        }

        Destroy(gameObject);
        return;
    }

}

}