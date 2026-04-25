using GondrLib.Events;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Works.CJW.Code.Combat;
using Works.CJW.Code.Input;
using Works.Hee.Code;

public class ChangeStageManager : MonoBehaviour
{
    public static ChangeStageManager Instance;

    public bool isTutorial;

    public bool isBossStage;

    private bool isPressR = false;

    private bool iss = false;

    public Animator changeStageAnim;

    private bool _isBossStun;

    private float time;
    [SerializeField] private PlayerInputSO playerInput;
    [Header("Ui")]
    public TextMeshProUGUI TimeText;
    public Image TimeGauge;

    private void Awake()
    {
        if(Instance==null) Instance=this;

        Bus<BossStunStartEvent>.onEvent += HandleBossStunStartEvent;
        Bus<BossStunEndEvent>.onEvent += HandleBossStunEndEvent;
        playerInput.OnChangePressed += HandleChange;
    }

    private void HandleChange()
    {
        if (!iss)
        {
            iss = true;
            isPressR = true;
        }
    }

    private void OnDestroy()
    {
        Bus<BossStunStartEvent>.onEvent -= HandleBossStunStartEvent;
        Bus<BossStunEndEvent>.onEvent -= HandleBossStunEndEvent;
        playerInput.OnChangePressed -= HandleChange;
    }

    private void HandleBossStunStartEvent(BossStunStartEvent evt)
    {
        _isBossStun = true;
    }

    private void HandleBossStunEndEvent(BossStunEndEvent evt)
    {
        _isBossStun = false;
    }

    void Update()
    {
        if (isTutorial)
        {
            if (isBossStage)
            {
                if (isPressR)
                {
                    isBossStage = false;
                    isPressR = false;
                    StartCoroutine(Spin());
                }
            }
            else
            {
                if (time <= 20)
                {
                    time += Time.deltaTime;
                    TimeGauge.fillAmount = 1 - time / 20;
                    TimeText.text = "수확 " + Mathf.Floor(21 - time).ToString() + "초 남음";

                    if (isPressR)
                    {
                        isPressR = false;
                        isBossStage = true;
                        StartCoroutine(Spin());
                    }
                }
                else
                {
                    isBossStage = true;
                    StartCoroutine(Spin());
                }
            }
        }
        else
        {
            if (isBossStage)
            {
                if (_isBossStun)
                {
                    TimeText.text = "현실로 진입 할 수 있습니다";
                    if (isPressR)
                    {
                        isBossStage = false;
                        isPressR = false;
                        StartCoroutine(Spin());
                    }
                }
                else
                {
                    TimeText.text = "현실로 진입 할 수 없습니다";
                }
            }
            else
            {
                if (time <= 20)
                {
                    time += Time.deltaTime;
                    TimeGauge.fillAmount = 1 - time / 20;
                    TimeText.text = "수확 " + Mathf.Floor(21 - time).ToString() + "초 남음";

                    if (isPressR)
                    {
                        isPressR = false;
                        isBossStage = true;
                        StartCoroutine(Spin());
                    }
                }
                else
                {
                    isBossStage = true;
                    StartCoroutine(Spin());
                    Player.instance.transform.position = new Vector3(0, -3.3f, 0);
                }
            }
        }
        
    }

    IEnumerator Spin()
    {
        if (isTutorial == false)
        {
            MapRotateEvent rotateEvent = new MapRotateEvent(isBossStage);
            Bus<MapRotateEvent>.Raise(rotateEvent);
        }
        
        time = 0;

        Player.instance.collider.isTrigger = true;
        Player.instance.rb.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY;
        changeStageAnim.SetBool("BossStage", isBossStage);

        if(isTutorial == false)
        {
            if (isBossStage)
            {
                //������ ����
            }
            else
            {
                EnemyManager.instance.Spawn();

            }
        }

        yield return new WaitForSecondsRealtime(1.8f);
        iss = false;
        Player.instance.collider.isTrigger = false;
        Player.instance.rb.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.None;
    }
}

public class MapRotateEvent : IEvent 
{
    public bool isBossStage;
    public MapRotateEvent(bool isBossStage)
    {
        {
            this.isBossStage = isBossStage;
        }
    }
}
