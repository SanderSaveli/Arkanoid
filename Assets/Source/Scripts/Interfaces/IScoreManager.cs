namespace MiniIT.ARKANOID
{
    public interface IScoreManager
    {
        public int Score { get; }
        public void AddScore(int score);
    }
}
