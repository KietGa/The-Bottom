using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public bool isEnemy;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() && !isEnemy)
        {
            transform.parent.GetComponent<Ally>().AttackMode();
        }
        else if (collision.GetComponent<Ally>() && isEnemy)
        {
            transform.parent.GetComponent<Enemy>().AttackMode();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() && !isEnemy)
        {
            transform.parent.GetComponent<Ally>().NonAttackMode();
        }
    }
}
