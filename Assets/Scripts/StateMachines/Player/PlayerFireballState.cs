using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFireballState : PlayerBaseState
{
    private float fireballEmissionDuration = 0.95f;
    private float fireballTimerCounter = 0f;
    //private GameObject fireballStartingPoint;


    private readonly int NBase_Fireball = Animator.StringToHash("NBase_Fireball");

    public PlayerFireballState(PlayerStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        stateMachine.fireballCooldownCounter = stateMachine.PlayerData.fireballDelay;

        //animation
        stateMachine.Animator.Play(NBase_Fireball);
        stateMachine.flappingSound.Stop();
        stateMachine.fireballSound.Play();
        //rend pas bien
        //stateMachine.growlSound.Play();

        stateMachine.canFireball = false;
        stateMachine.isStunnable = false;

        stateMachine.gameObject.GetComponentInChildren<SpriteRenderer>().color = Color.green;

        stateMachine.rb2D.velocity = Vector3.zero;

        stateMachine.PlayerCoroutinesScript.StartCoroutine(stateMachine.PlayerCoroutinesScript.countingFireballReload());

        Debug.Log(stateMachine.lastMovementDirection);


        if(stateMachine.lastMovementDirection.y > 0)
        {
            GameObject.Instantiate(stateMachine.FireballPrefab, new Vector2(stateMachine.fireballStartingPointUp.transform.position.x, stateMachine.fireballStartingPointUp.transform.position.y), UnityEngine.Quaternion.Euler(stateMachine.transform.localRotation.x,
                                                                                                                                                                                                       stateMachine.transform.localRotation.y,
                                                                                                                                                                                                       90
                                                                                                                                                                                                       ));

            GameObject.Instantiate(stateMachine.FireBreathPS, new Vector2(stateMachine.fireballStartingPointUp.transform.position.x, stateMachine.fireballStartingPointUp.transform.position.y), new Quaternion(stateMachine.transform.localRotation.x,
                                                                                                                                                                                                            stateMachine.transform.localRotation.y,
                                                                                                                                                                                                            stateMachine.transform.localRotation.z,
                                                                                                                                                                                                            stateMachine.transform.localRotation.w));

        }
        if (stateMachine.lastMovementDirection.y < 0)
        {
            GameObject.Instantiate(stateMachine.FireballPrefab, new Vector2(stateMachine.fireballStartingPointDown.transform.position.x, stateMachine.fireballStartingPointDown.transform.position.y), Quaternion.Euler(stateMachine.transform.localRotation.x,
                                                                                                                                                                                                       stateMachine.transform.localRotation.y,
                                                                                                                                                                                                       -90
                                                                                                                                                                                                        ));

            GameObject.Instantiate(stateMachine.FireBreathPS, new Vector2(stateMachine.fireballStartingPointDown.transform.position.x, stateMachine.fireballStartingPointDown.transform.position.y), new Quaternion(stateMachine.transform.localRotation.x,
                                                                                                                                                                                                            stateMachine.transform.localRotation.y,
                                                                                                                                                                                                            stateMachine.transform.localRotation.z,
                                                                                                                                                                                                            stateMachine.transform.localRotation.w));

        }
        if (stateMachine.lastMovementDirection.y == 0)
        {
            GameObject.Instantiate(stateMachine.FireballPrefab, new Vector2(stateMachine.fireballStartingPoint.transform.position.x, stateMachine.fireballStartingPoint.transform.position.y), new Quaternion(stateMachine.transform.localRotation.x,
                                                                                                                                                                                                       stateMachine.transform.localRotation.y,
                                                                                                                                                                                                       stateMachine.transform.localRotation.z,
                                                                                                                                                                                                       stateMachine.transform.localRotation.w));

            GameObject.Instantiate(stateMachine.FireBreathPS, new Vector2(stateMachine.fireballStartingPoint.transform.position.x, stateMachine.fireballStartingPoint.transform.position.y), new Quaternion(stateMachine.transform.localRotation.x,
                                                                                                                                                                                                            stateMachine.transform.localRotation.y,
                                                                                                                                                                                                            stateMachine.transform.localRotation.z,
                                                                                                                                                                                                            stateMachine.transform.localRotation.w));

        }


    }
    public override void Tick(float deltaTime)
    {
        if (fireballTimerCounter < fireballEmissionDuration)
        {
            fireballTimerCounter += Time.deltaTime;
        }
        else
        {
            stateMachine.SwitchState(new PlayerMainState(stateMachine));
            fireballTimerCounter = 0f;
        }
    }

    public override void Exit()
    {
        stateMachine.gameObject.GetComponentInChildren<SpriteRenderer>().color = Color.white;

        //stateMachine.fireballSound.Stop();
        //stateMachine.canFireball = true;

    }
}
