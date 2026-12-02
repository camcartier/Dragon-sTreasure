using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateMachine : StateMachine
{
    [field: SerializeField] public InputReader InputReader { get; private set; }
    //[field: SerializeField] public ForceReceiver ForceReceiver { get; private set; }
    //n a pas servi avec ce nom la 

    //Movement
    [field: SerializeField] public Animator Animator { get; set; }
    [field: SerializeField] public Rigidbody2D rb2D { get; private set; }
    [field: SerializeField] public SpriteRenderer MainSpriteRenderer { get; private set; }

    //[field: SerializeField] public SpriteRenderer[] MainSpriteRendererArray { get; private set; }

    [field: SerializeField] public GameObject PlayerVisualsAndCollidersGO { get; private set; }


    //Stats, Health and Mana
    [field: SerializeField] public PlayerData PlayerData { get; private set; }
    [field: SerializeField] public PlayerCurrentHealthAndMana PlayerCurrentHealthAndMana { get;  set; }

    [field: SerializeField] public PlayerManaManager PlayerManaManager;

    [field: SerializeField] public GetAttackTargets getAttackTargets;

    [field: SerializeField] public bool facingRight { get;  set; }



    //Firing bullets
    //[field: SerializeField] public bool canFire { get; private set; }
    //[field: SerializeField] public bool isFiring { get; private set; }
    [field: SerializeField] public GameObject BulletPrefab { get; private set; }
    //[field: SerializeField] public bool hasInfiniteMana { get; set; }

    //FXs
    //[field: SerializeField] public GameObject diggingFX { get; private set; }

    [field: SerializeField] public bool isAttacking { get; set; }
    [field: SerializeField] public bool isBiting { get; set; }
    [field: SerializeField] public bool isHeadbutt { get; set; }

    //stun and knockback
    public string KNOCKBACK;
    [field: SerializeField] public bool isStunnable { get;  set; }
    [field: SerializeField] public float stunDuration { get; set; }
    [field: SerializeField] public Vector2 knockbackDirection { get; set; }
    [field: SerializeField] public int knockbackForce { get; private set; }
    
    //celui la devrait etre dans le playerData
    [field: SerializeField] public float knockBackDuration { get; private set; }
    [field: SerializeField] public int knockBackDistance { get; private set; }


    //so we don't get back in hurt state when in contact and dead
    [field: SerializeField] public bool isDead { get; set; }
    [field: SerializeField] public List<Collider2D> Colliders { get;  set; }

    [field: SerializeField] public bool isHurt { get; set; }

    //pour qu'on se fasse pas marave comme une victime
    [field: SerializeField] public bool isInvulnerable  { get; set; }
    [field: SerializeField] public PlayerCoroutinesScript PlayerCoroutinesScript { get; private set; }


    //Use
    [field: SerializeField] public bool isUsing { get; set; }

    //Animation curves
    [field: SerializeField] public AnimationCurve HeadbuttCurve { get; set; }
    [field: SerializeField] public GameObject HeadbuttFXPOS { get; private set; }
    [field: SerializeField] public GameObject HeadbuttFXPrefab { get; private set; }
    [field: SerializeField] public AnimationCurve BiteCurve { get; set; }



    //Dash
    public string DASH;
    [field: SerializeField] public AnimationCurve DashCurve { get; set; }
    [field: SerializeField] public bool canDash { get; set; }
    [field: SerializeField] public bool isDashing { get; set; }
    //[field: SerializeField] public float dashDuration { get; private set; }
    [field: SerializeField] public float dashCooldownCounter { get;  set; }
    //[field: SerializeField] public float dashCooldown { get; private set; }
    [field: SerializeField] public Vector2 lastMovementDirection { get; set; }


    //Fireball
    public string FIREBALL;
    [field: SerializeField] public bool canFireball { get; set; }
    [field: SerializeField] public float fireballCooldownCounter { get; set; }
    [field: SerializeField] public GameObject fireballStartingPoint { get; private set; }
    //[field: SerializeField] public GameObject fireballStartingPointSide { get; private set; }
    [field: SerializeField] public GameObject fireballStartingPointUp { get; private set; }
    [field: SerializeField] public GameObject fireballStartingPointDown { get; private set; }
    [field: SerializeField] public GameObject FireballPrefab { get; private set; }
    [field: SerializeField] public GameObject FireBreathPS { get; private set; }


    //Repulse
    public string REPULSE;
    [field: SerializeField] public bool canRepulse { get; set; }
    //[field: SerializeField] public int repulseForce { get; set; }
    [field: SerializeField] public float repulseCooldownCounter { get; set; }
    [field: SerializeField] public GameObject repulseFX { get; private set; }
    [field: SerializeField] public GameObject repulsePS { get; private set; }

    //Leveling up
    //[field: SerializeField] public int currentLevelStored { get; set; }
    //[field: SerializeField] public TreasureData TreasureData { get; set; }
    //[field: SerializeField] public LevelingUpTimer LevelingUpTimer { get; set; }

    //public List<GameObject> LvlsObjects = new List<GameObject> ();


    [field: SerializeField] public GameObject goldFXPOS { get; set; }

    //General
    public GameManager GameManager { get; set; }
    [field: SerializeField] public PlayerInstantiateStuff InstantiateStuff { get; set; }
    public Transform MainCameraTransform { get; private set; }
    [field: SerializeField] public CameraCoroutines CameraCoroutines { get; private set; }
    [field: SerializeField] public CameraData CameraData { get; set; }

    public CinemachineVirtualCamera CinemachineVirtualCamera { get; set; }

    public string SOUDNS;
    [field: SerializeField] public AudioSource flappingSound { get; set; }
    [field: SerializeField] public AudioSource dashingSound { get; set; }
    [field: SerializeField] public AudioSource fireballSound { get; set; }
    [field: SerializeField] public AudioSource biteSound { get; set; }
    [field: SerializeField] public AudioSource growlSound { get; set; }
    [field: SerializeField] public AudioSource hurtSound { get; set; }

    //[field: SerializeField] public GameObject StartingTextPanel { get; private set; }

    void Start()
    {
        GameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        MainCameraTransform = Camera.main.transform;
        CinemachineVirtualCamera = GameObject.Find("CinemachineVirtualCamera").GetComponent<CinemachineVirtualCamera>();

        if (Animator == null)
        {
            Animator = gameObject.GetComponentInChildren<Animator>();
        }
        
        SwitchState(new PlayerStartGameState(this));

        
    }

}
