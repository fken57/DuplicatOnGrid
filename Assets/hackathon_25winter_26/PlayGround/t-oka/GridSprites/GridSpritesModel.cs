using UnityEngine;

public class GridSpritesModel : MonoBehaviour
{
    [SerializeField] GridSpritesView _view;
    [SerializeField] GridString _type;
    public void Setup(GridString type)
    {
        _type = type;
        _view.SetUP(this);
    }

    public GridString GetGridString()
    {
        return _type;
    }
}
