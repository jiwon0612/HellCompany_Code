using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using Works.CJW.Code.Input;

namespace Works.Hee.Code
{
    public class Tutorial : MonoBehaviour
    {
        [SerializeField] private CanvasGroup tutorialGroup;
        [SerializeField] private CanvasGroup keyGuideGroup;
        [SerializeField] private CanvasGroup keyGuide2Group;
        [SerializeField] private CanvasGroup keyGuide3Group;
        [SerializeField] private CanvasGroup SkillKeyGuideGroup;
        [SerializeField] private TMP_Text tutorialText;
        [SerializeField] private PlayerInputSO playerInputSO;
        [SerializeField] private List<GameObject> testEnemys;

        bool moveInput;
        bool jumpInput;
        bool attackInput;
        bool dashInput;
        bool changeInput;

        private bool isMoveEnded;
        private bool isAttackEnded;

        void NextText(string contents)
        {
            tutorialText.DOFade(0, 0.3f).OnComplete(() =>
            {
                tutorialText.text = contents;
                tutorialText.DOFade(1, 0.3f);
            });
        }

        private void Awake()
        {
            playerInputSO.OnAttackPressed += OnAttack;
            playerInputSO.OnDashPressed += OnDash;
            playerInputSO.OnJumpPressed += OnJump;
            playerInputSO.OnChangePressed += OnChange;
        }

        private void OnDestroy()
        {
            playerInputSO.OnAttackPressed -= OnAttack;
            playerInputSO.OnDashPressed -= OnDash;
            playerInputSO.OnJumpPressed -= OnJump;
        }

        private void OnChange()
        {
            if (isAttackEnded)
                changeInput = true;
        }

        void OnAttack(bool pressed)
        {
            if (pressed && isMoveEnded) attackInput = true;
        }

        void OnDash(bool pressed)
        {
            if (pressed && isMoveEnded) dashInput = true;
        }

        void OnJump()
        {
            jumpInput = true;
        }

        IEnumerator Start()
        {
            Player.instance.rb.linearVelocity = Vector2.zero;
            Player.instance.enabled = false;

            tutorialGroup.DOFade(1, 0.3f);

            NextText("저승주식회사에 오신 것을 환영합니다.");
            yield return new WaitForSeconds(3f);

            NextText("간단한 조작과 전투를 안내해드리겠습니다.");
            yield return new WaitForSeconds(3f);

            NextText("먼저 이동과 점프입니다.");
            yield return new WaitForSeconds(3f);

            tutorialText.DOFade(0, 0.3f);
            yield return new WaitForSeconds(2f);

            keyGuideGroup.DOFade(1, 0.4f);
            Player.instance.enabled = true;

            yield return new WaitUntil(() =>
                Mathf.Abs(playerInputSO.MovementKey.x) > 0.1f ||
                Mathf.Abs(playerInputSO.MovementKey.y) > 0.1f
            );

            moveInput = true;

            yield return new WaitUntil(() => jumpInput);

            keyGuideGroup.DOFade(0, 0.3f);
            yield return new WaitForSeconds(1f);

            NextText("좋아요.");
            yield return new WaitForSeconds(2f);

            NextText("이제 전투 조작입니다.");
            Player.instance.isAttackLock = false;
            Player.instance.isDashLock = false;
            yield return new WaitForSeconds(3f);

            tutorialText.DOFade(0, 0.3f);
            isMoveEnded = true;
            yield return new WaitForSeconds(0.4f);

            keyGuide2Group.DOFade(1, 0.4f);

            yield return new WaitUntil(() => attackInput);
            yield return new WaitUntil(() => dashInput);

            yield return new WaitForSeconds(2f);
            keyGuide2Group.DOFade(0, 0.4f);
            yield return new WaitForSeconds(2f);

            NextText("공격과 대쉬를 조합해 싸울 수 있습니다.");
            yield return new WaitForSeconds(3f);

            NextText("대쉬 후 공격으로 타이밍을 맞춰보세요.");
            yield return new WaitForSeconds(4f);

            NextText("영혼 코스트를 사용해 허수아비를 공격해보세요.\n코스트는 좌측 상단에 표시됩니다.");
            Player.instance.isSkillLock = false;
            yield return new WaitForSeconds(3f);

            SkillKeyGuideGroup.DOFade(1, 0.4f);
            yield return new WaitForSeconds(3f);
            SkillKeyGuideGroup.DOFade(0, 0.4f);

            yield return new WaitForSeconds(4f);
            yield return new WaitUntil(() => CurrencyUIManager.instance._currentSoul < 3);

            NextText("코스트가 부족해졌습니다.");
            yield return new WaitForSeconds(3f);

            NextText("현실 세계로 이동해 코스트를 회복하세요.");
            yield return new WaitForSeconds(4f);

            isAttackEnded = true;
            tutorialText.DOFade(0, 0.3f);

            keyGuide3Group.DOFade(1, 0.4f);
            yield return new WaitUntil(() => changeInput);
            keyGuide3Group.DOFade(0, 0.4f);

            NextText("이곳에는 영혼들이 존재합니다.");
            yield return new WaitForSeconds(3f);

            NextText("현실 세계에서는 스킬을 사옹 할 수 없습니다..");
            yield return new WaitForSeconds(3f);

            NextText("영혼을 수확하면 영혼 코스트를 얻습니다.");
            yield return new WaitForSeconds(4f);

            NextText("랜턴으로 비췄을 때 빨간 테두리의 영혼은\n수확 시 패널티가 발생합니다.");
            yield return new WaitForSeconds(5f);

            NextText("근접 영혼은 빠르게 처치하지 않으면\n대쉬 후 폭발합니다.");
            yield return new WaitForSeconds(5f);

            NextText("청록색 게이지는 현실에 머물 수 있는 시간입니다.");
            yield return new WaitForSeconds(4f);

            NextText("저승과 현실을 오가며 코스트와 시간을 관리하세요.");
            yield return new WaitForSeconds(5f);

            NextText("튜토리얼은 여기까지입니다.\n튜토리얼 중에는 피해를 받지 않습니다.");
            yield return new WaitForSeconds(5f);

            tutorialGroup.DOFade(0, 0.4f);
            yield return new WaitForSeconds(5f);

            FadeManager.instance.FadeSceneChange("Hee", 1);
        }
    }
}
