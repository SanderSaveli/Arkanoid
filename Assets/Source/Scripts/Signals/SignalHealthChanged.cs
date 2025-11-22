namespace MiniIT.ARKANOID
{
    public readonly struct SignalHealthChanged
    {
        public readonly int CurrentHealth;
        public readonly int DeltaHealth;

        public SignalHealthChanged(int currentHealth, int deltaHealth)
        {
            CurrentHealth = currentHealth;
            DeltaHealth = deltaHealth;
        }
    }
}
