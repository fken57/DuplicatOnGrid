using R3;
using UnityEditor.SceneManagement;
using UnityEngine;

public class StageInformationModel : MonoBehaviour
{
    [SerializeField] SerializableReactiveProperty<AuthorIcon> _authorIcon;
    [SerializeField] SerializableReactiveProperty<string> _stageTitle;
    [SerializeField] StageInformationView _view;

    void Start()
    {
        _view.SetUP(this);
        var dataHub = DataHub.Instance;
        _authorIcon.Value = dataHub.GetAuthorIcon();
        _stageTitle.Value = dataHub.GetStageTitle();
    }

    public ReadOnlyReactiveProperty<AuthorIcon> AuthorIconRp => _authorIcon;
    public ReadOnlyReactiveProperty<string> StageTitleRp => _stageTitle;
}
