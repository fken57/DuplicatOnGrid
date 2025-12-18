using System.Collections.Generic;
using TMPro;
using UnityEngine;
using R3;
using UnityEngine.UI;
using Unity.VisualScripting;

public class ClearConditionPanelView : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI goalCountUpperThresholdText;//ゴール数の条件
    [SerializeField] TextMeshProUGUI requiredThresholdText;

    [SerializeField] Image conditionImage;//条件画像
    [SerializeField] Image requiredThresholdImage;//必要閾値画像
    [SerializeField] Sprite playerSummitSprite;//プレイヤーの頂上画像
    [SerializeField] Sprite goalSprite;//ゴール画像
    [SerializeField] List<Sprite> conditionSprites;

    public void SetUP(ClearConditionPanelModel model)
    {
        
        Observable.CombineLatest(
            model.ClearConditionRp,
            model.RequiredThresholdRp,
            model.IsAllClearRp,
            model.GoalCountUpperThresholdRp,
        (condition, threshold, isAllClear, goal) => (condition, threshold, isAllClear, goal)
    ).Subscribe(tuple =>
        {
            Conditions condition = tuple.Item1;
            long threshold = tuple.Item2;
            bool isAllClear = tuple.Item3;
            int goalCountUpperThreshold = tuple.Item4;

            if(isAllClear)
            {
                goalCountUpperThresholdText.text = "All";
            }
            else
            {
                goalCountUpperThresholdText.text = goalCountUpperThreshold > 0 ? $"{goalCountUpperThreshold}" : "";
            }

            // 必要閾値の表示
            requiredThresholdText.text = threshold > 0?$"{threshold}" :"";

            if(conditionImage != null)
            {
                if(conditionSprites != null && condition == Conditions.Summit)
                {
                    conditionImage.enabled = true;
                    conditionImage.sprite = playerSummitSprite;
                }
                else if(conditionSprites != null && (int)condition>=0 && (int)condition < conditionSprites.Count)
                {
                    conditionImage.enabled = true;
                    conditionImage.sprite = goalSprite;
                }
                else
                {
                    conditionImage.enabled = false;
                }
            }

            if(requiredThresholdImage != null)
            {
                if(threshold > 0)
                {
                    if((int)condition >=0 && (int)condition < conditionSprites.Count)
                    {
                        requiredThresholdImage.enabled = true;
                        requiredThresholdImage.sprite = conditionSprites[(int)condition];
                    }
                    else
                    {
                        requiredThresholdImage.enabled = false;
                    }
                }
                else
                {
                    requiredThresholdImage.enabled = false;
                }
            }
        });
    }
}
