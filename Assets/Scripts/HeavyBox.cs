using UnityEngine;

// Ağır kutu: sadece güçlü robot yandan iterken yatayda serbest, yoksa kilitli (küçük robot kıpırdatamaz).
[RequireComponent(typeof(Rigidbody2D))]
public class HeavyBox : MonoBehaviour
{
    public Rigidbody2D strong;
    public float pushSpeed = 1.5f;   // iterken robotun hızı (yürüme 4)

    Rigidbody2D rb; bool pushed;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    void OnCollisionStay2D(Collision2D c)
    {
        if (c.rigidbody == strong && Mathf.Abs(c.GetContact(0).normal.x) > 0.5f) pushed = true;
    }

    void FixedUpdate()
    {
        rb.constraints = RigidbodyConstraints2D.FreezeRotation | (pushed ? 0 : RigidbodyConstraints2D.FreezePositionX);
        // İterken yavaşlar; kutudan uzaklaşırken normal hızda yürür.
        float dir = Mathf.Sign(rb.position.x - strong.position.x);
        if (pushed && strong.linearVelocityX * dir > pushSpeed) strong.linearVelocityX = dir * pushSpeed;
        pushed = false;
    }
}
