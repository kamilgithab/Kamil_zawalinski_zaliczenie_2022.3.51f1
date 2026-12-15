using UnityEngine;

public class Goomba : MonoBehaviour
{
    public float speed = 2f;
    public bool facingRight = false;
    public LayerMask wallLayer;
    void Start()
    {
        
    }

    
    void Update()
    {
        int direction = facingRight ? 1 : -1;
        RaycastHit2D hit = Physics2D.Raycast(this.transform.position,Vector2.right * direction,0.6f, wallLayer);
        Debug.DrawRay(this.transform.position,Vector2.right * direction * 0.6f,Color.red);
        if (hit)
        {
            Flip();
        }


        this.transform.position += Vector3.right * speed * direction * Time.deltaTime;
    }

    
    void Flip()
    {
        Vector2 currentScale = this.transform.localScale;
        currentScale.x *= -1;
        this.transform.localScale = currentScale;

        facingRight = !facingRight;
    }
}
