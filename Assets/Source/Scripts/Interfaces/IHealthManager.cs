namespace MiniIT.ARKANOID
{
    public interface IHealthManager
    {
        public int Health { get; }

        public void TakeDamage();

        public void AddHealth(int health);
    }
}
