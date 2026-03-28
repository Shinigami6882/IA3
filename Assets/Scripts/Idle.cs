using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class Idle : State //Clase Idle que hereda de State
{
    public Idle(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player) : base(_npc, _agent, _anim, _player)
    {
        name = STATE.IDLE;
    }

    //Debemos ahora crear las 3 funciones (public override) para las etapas de Enter, Update y Exit de esta clase/estado
    float timer;

    public override void Enter()
{
    timer = 0;
    anim.Play("Rifle Idle");
    base.Enter();
}

    public override void Update()
    {
    timer += Time.deltaTime;

    if (timer > 4)
    {
        nextState = new Patrol(npc, agent, anim, player);
        stage = EVENT.EXIT;
            }
    }

    public override void Exit()
    {
    anim.SetBool("isIdle", false);
    base.Exit();
    }

}
