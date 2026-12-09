using Utils;

public class GameManager : SingletonUtility<GameManager>
{
    public int CurrentOhmValue { private set; get; }
    public override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    public void UpdateCurrentOhmValue(int value)
    {
        CurrentOhmValue = value;
    }
}
