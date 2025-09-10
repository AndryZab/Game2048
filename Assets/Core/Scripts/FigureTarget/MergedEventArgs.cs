public class MergedEventArgs
{
    public int _value { get; }
    public int _score { get; }

    public MergedEventArgs(int value, int score)
    {
        _value = value;
        _score = score;
    }
}