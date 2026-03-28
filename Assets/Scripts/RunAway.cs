using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class RunAway : State
{
    //Si definimos como global "safeLocation" podremos acceder desde toda la clase
    GameObject safeLocation;
    public RunAway(GameObject _npc, NavMeshAgent _agent, Animator _anim, Transform _player) : base(_npc, _agent, _anim, _player)
    {
        name = STATE.RUNAWAY;
        safeLocation = GameObject.FindGameObjectWithTag("Safe");
    }
   public override void Enter()
{
    agent.SetDestination(safeLocation.transform.position);
    anim.Play("Rifle Run");
    base.Enter();
}

public override void Update()
{
    if (!agent.pathPending && agent.remainingDistance < 0.5f)
    {
        nextState = new Patrol(npc, agent, anim, player);
        stage = EVENT.EXIT;
    }
}

public override void Exit()
{
    anim.SetBool("isRunning", false);
    base.Exit();
}

}
