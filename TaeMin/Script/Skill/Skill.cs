using GondrLib.SoundSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using Works.Hee.Code;

public class Skill : MonoBehaviour
{
    [Header("Skill_1")]
    public float coolTime1 = 1f;
    public Image cool1Ui;
    private float cool1;
    private bool isActive1 = false;
    public Fire fire;
    public Transform lantern;
    public float enemyCheckRadius = 14f;
    public LayerMask enemyLayer;
    public Transform[] targets;

    [Header("Skill_2")]
    public float coolTime2 = 10;
    public Image cool2Ui;
    private float cool2;
    public GameObject healParticle;

    [Header("Skill_3")]
    public float coolTime3 = 12;
    public Image cool3Ui;
    private float cool3;
    public GameObject shild;
    public bool isShild = false;

    [Header("Skill_4")]
    public float coolTime4 = 13;
    public Image cool4Ui;
    private float cool4;
    public GameObject upgradeEffect;

    [Header("Skill_5")]
    public float coolTime5 = 20;
    public Image cool5Ui;
    private float cool5;

    private void Update()
    {
        if (Player.instance.isSkillLock) return;

        if (ChangeStageManager.Instance.isBossStage)
        {
            if (Input.GetKeyDown("1") && cool1 <= 0)
            {
                Skill_1(3);
                
            }
            else if (Input.GetKeyDown("2") && cool2 <= 0)
            {
                Skill_2(3);
                SoundManager.Instance.Play("HEAL");
            }
            else if (Input.GetKeyDown("3") && cool3 <= 0)
            {
                SoundManager.Instance.Play("GUARD");

                Skill_3(2);
            }
            else if (Input.GetKeyDown("4") && cool4 <= 0)
            {
                SoundManager.Instance.Play("BUFF");

                Skill_4(4);
            }
        }
        
        if (cool1 > 0) cool1 -= Time.deltaTime;
        if (cool2 > 0) cool2 -= Time.deltaTime;
        if (cool3 > 0) cool3 -= Time.deltaTime;
        if (cool4 > 0) cool4 -= Time.deltaTime;
        if (cool5 > 0) cool5 -= Time.deltaTime;

        cool1Ui.fillAmount = cool1/coolTime1;
        cool2Ui.fillAmount = cool2/coolTime2;
        cool3Ui.fillAmount = cool3 / coolTime3;
        cool4Ui.fillAmount = cool4 / coolTime4;
        cool5Ui.fillAmount = cool5 / coolTime5;
    }

    #region ��ų1 �� (3�ڽ�Ʈ)
    public void Skill_1(int cost)
    {
        if (CurrencyUIManager.instance._currentSoul < cost) return;
        cool1 = coolTime1;
        CurrencyUIManager.instance.RemoveSoul(cost);
        UpdateTargets();
        StartCoroutine(FireCoroutine());
    }

    void UpdateTargets()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(
            lantern.position,
            enemyCheckRadius,
            enemyLayer
        );

        targets = new Transform[hitEnemies.Length];
        for (int i = 0; i < hitEnemies.Length; i++)
        {
            targets[i] = hitEnemies[i].transform;
        }
    }

    IEnumerator FireCoroutine()
    {
        isActive1 = true;
        var wait = new WaitForSeconds(0.01f);

        float timer = 0f;
        while (timer < 0.3f)
        {
            if (targets.Length > 0)
            {
                SoundManager.Instance.Play(name: "FIRESHOOT");

                Transform target = targets[Random.Range(0, targets.Length)];

                var temp = Instantiate(fire);
                temp.InitBullet(lantern.position, target.position, Random.Range(1f, 1.9f));
                temp.Direct(target.position);
                Destroy(temp.gameObject, 5);
            }

            timer += 0.05f;
            yield return wait;
        }

        isActive1 = false;
    }
    #endregion

    #region ��ų 2 �� (3�ڽ�Ʈ)
    public void Skill_2(int cost)
    {
        if (CurrencyUIManager.instance._currentSoul < cost) return;
        cool2 = coolTime2;
        CurrencyUIManager.instance.RemoveSoul(cost);

        Instantiate(healParticle, transform.position, transform.rotation);

        Player.instance.hp += 3;

        if (Player.instance.hp > Player.instance.maxHp)
            Player.instance.hp = Player.instance.maxHp;

        CurrencyUIManager.instance.RefreshHealth(Player.instance.hp);
    }
    #endregion

    #region 3 ��ȣ�� (2�ڽ�Ʈ)
    public void Skill_3(int cost)
    {
        if (CurrencyUIManager.instance._currentSoul < cost) return;
        cool3 = coolTime3;
        CurrencyUIManager.instance.RemoveSoul(cost);

        isShild = true;
        shild.SetActive(true);
    }
    #endregion

    #region 4 ��Ÿ��ȭ (4�ڽ�Ʈ)
    public void Skill_4(int cost)
    {
        if (CurrencyUIManager.instance._currentSoul < cost) return;
        cool4 = coolTime4;
        CurrencyUIManager.instance.RemoveSoul(cost);

        StartCoroutine(UpgradeAttack(Player.instance.attackCoolTime, Player.instance.dashDistance));
    }

    IEnumerator UpgradeAttack(float defaultCoolTime, float defaultDashDistance)
    {
        upgradeEffect.SetActive(true);

        Player.instance.attackCoolTime = 0.4f;
        Player.instance.dashDistance = 18;
        Player.instance.attack.transform.localScale = new Vector3(30, 10, 1);

        yield return new WaitForSecondsRealtime(9);

        upgradeEffect.SetActive(false);

        Player.instance.attack.transform.localScale = new Vector3(23.79073f, 6.648519f, 1);
        Player.instance.attackCoolTime = defaultCoolTime;
        Player.instance.dashDistance = defaultDashDistance;
    }
    #endregion
}
