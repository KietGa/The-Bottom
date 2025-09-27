using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Troop
{
    [SerializeField] protected float moveSpeed = 1f;
    [SerializeField] protected float size;
    [SerializeField] protected int prize;
    [SerializeField] protected float speed;
    public override void Awake()
    {
        base.Awake();
    }

    public override void Start()
    {
        base.Start();
        moveSpeed = Random.Range(0.8f, 1.2f);
        anim.speed = moveSpeed;
        size = Random.Range(0.25f, 0.31f);
        prize = Random.Range(3, 8);
        anim.SetTrigger("MoveTrigger");
    }

    public override void Update()
    {
        base.Update();
    }

    public override void AttackMode()
    {
        base.AttackMode();

        float ran = Random.Range(3f, 8f);
        anim.speed = 1;
        Invoke("Death", ran);
    }

    private void Death()
    {
        MissionManager.MMInstance.AddEnemyKill();
        GameManager.GMInstance.AddMoney(prize);
        GetComponent<BoxCollider2D>().enabled = false;
        anim.SetTrigger("DeathTrigger");
        Destroy(gameObject, 2.5f);
    }

    public override void NonAttack()
    {
        rb.velocity = new Vector2(moveSpeed, 0);
    }
}
