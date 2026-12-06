namespace Furtardew.Farming
{
    /// <summary>Daily military grain quota (군량미 할당량) bookkeeping.</summary>
    public sealed class QuotaLedger
    {
        public int Target { get; private set; }
        public int Submitted { get; private set; }

        public int Shortfall => Submitted >= Target ? 0 : Target - Submitted;
        public bool IsMet => Submitted >= Target;

        public void Submit(int amount)
        {
            if (amount > 0)
            {
                Submitted += amount;
            }
        }

        public void Reset(int target)
        {
            Target = target;
            Submitted = 0;
        }

        public void Restore(int target, int submitted)
        {
            Target = target;
            Submitted = submitted;
        }
    }
}
