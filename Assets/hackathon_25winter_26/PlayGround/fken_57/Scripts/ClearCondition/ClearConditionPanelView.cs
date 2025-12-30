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

    [SerializeField] Image _thresholdImage;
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
            long goalCountUpperThreshold = tuple.Item4;

            if(isAllClear)
            {
                goalCountUpperThresholdText.text = "All";
                goalCountUpperThresholdText.color = Color.white;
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

            if(_thresholdImage != null && !isAllClear && condition != Conditions.Summit)
            {
                if(0<=(int)condition && (int)condition < conditionSprites.Count && conditionSprites != null)
                {
                    _thresholdImage.enabled = true;
                    _thresholdImage.sprite = conditionSprites[(int)condition];
                    _thresholdImage.transform.localScale = new Vector3(-1,1,1);
                }
                else
                {
                    _thresholdImage.enabled = false;                    
                }
            }
            else
            {
                _thresholdImage.enabled = false;
                _thresholdImage.transform.localScale = new Vector3(1,1,1);                    
            }
        });
    }
}
