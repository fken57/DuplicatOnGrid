using R3;
using Unity.VisualScripting;
using UnityEngine;

public class ClearConditionPanelModel : MonoBehaviour
{
    [SerializeField] private ClearConditionPanelView _view;
    [SerializeField] private SerializableReactiveProperty<Conditions> _clearCondition;
    [SerializeField] private SerializableReactiveProperty<long> _requiredThreshold;
    [SerializeField] private SerializableReactiveProperty<bool> _isAllClear;
    [SerializeField] private SerializableReactiveProperty<long> _goalCountUpperThreshold;

    public ReadOnlyReactiveProperty<Conditions> ClearConditionRp => _clearCondition;
    public ReadOnlyReactiveProperty<long> RequiredThresholdRp => _requiredThreshold;

    public ReadOnlyReactiveProperty<bool> IsAllClearRp => _isAllClear;
    public ReadOnlyReactiveProperty<long> GoalCountUpperThresholdRp => _goalCountUpperThreshold;
    private GoalConditions _runtimeGoalConditions;
    void Start()
    {
        if(_view != null)
        {
            _view.SetUP(this);
        }
        _runtimeGoalConditions = DataHub.Instance.GetGoalConditions();
        AllSetup(_runtimeGoalConditions.goalConditions, _runtimeGoalConditions.goalThreshold, _runtimeGoalConditions.isAllGoalRequired, _runtimeGoalConditions.goalCountThreshold);
    }

    void AllSetup(Conditions condition, long threshold, bool isAllClear, long goalCountThreshold)
    {
        _clearCondition.Value = condition;
        _requiredThreshold.Value = threshold;
        _isAllClear.Value = isAllClear;
        _goalCountUpperThreshold.Value = goalCountThreshold;
    }
}
