using R3;

using UnityEngine;

public class StageInformationModel : MonoBehaviour
{
    [SerializeField] SerializableReactiveProperty<AuthorIcon> _authorIcon;
    [SerializeField] SerializableReactiveProperty<string> _stageTitle;
    [SerializeField] StageInformationView _view;
    [SerializeField] DifficultyCircle _difficulty_circle;

    void Start()
    {
        var dataHub = DataHub.Instance;
        _view.SetUP(this);
        _difficulty_circle.SetUp(dataHub.difficulty);
        _authorIcon.Value = dataHub.GetAuthorIcon();
        _stageTitle.Value = dataHub.GetStageTitle();
    }

    public ReadOnlyReactiveProperty<AuthorIcon> AuthorIconRp => _authorIcon;
    public ReadOnlyReactiveProperty<string> StageTitleRp => _stageTitle;
}
