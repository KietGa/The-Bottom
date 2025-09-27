using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Troop : MonoBehaviour
{ 
    protected bool isAttack;
    protected Animator anim;
    protected Rigidbody2D rb;

    public virtual void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    public virtual void Start()
    {
        isAttack = false;
    }

    public virtual void Update()
    {
        if (!isAttack)
        {
            NonAttack();
        }
    }

    public virtual void AttackMode()
    {
        isAttack = true;
        rb.velocity = Vector2.zero;
        anim.SetTrigger("AttackTrigger");
    }

    public virtual void NonAttack()
    {

    }
    public virtual void NonAttackMode()
    {

    }
}
