using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ally : Troop
{
    protected int enemyCount;

    public override void Awake()
    {
        base.Awake();
    }

    public override void Start()
    {
        base.Start();
    }

    public override void Update()
    {
        base.Update();
    }

    public override void AttackMode()
    {
        enemyCount++;
        base.AttackMode();
    }

    public override void NonAttackMode()
    {
        enemyCount--;

        if (enemyCount <= 0)
        {
            anim.SetTrigger("IdleTrigger");
        }
    }

    public void SetSpriteOrder(int order)
    {
        foreach (Transform body in transform.GetChild(0))
        {
            body.GetComponent<SpriteRenderer>().sortingOrder = order;

            foreach (Transform part in body)
            {
                part.GetComponent<SpriteRenderer>().sortingOrder = order;
            }
        }
    }
}
