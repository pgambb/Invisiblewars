namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        private AdvancedSkill tableAidOrder;
        internal bool RescueAidPending => rescueOffered;
        internal int LastAidFaithSpent { get; private set; }
        internal AdvancedSkill LastAidOrder { get; private set; }
        internal int RescueShield => AllyShield + (tableAidOrder == AdvancedSkill.HoldTheLine ? 1 : 0);
        internal bool CanAddAidOrder(AdvancedSkill order, bool attack) => Tabletop && CanChooseBearer && Faith >= 2 &&
            (attack ? attackAidPending && order == AdvancedSkill.PressTheAttack : rescueOffered && order == AdvancedSkill.HoldTheLine) &&
            Knows(order) && !IsFaithAbilityLocked(AdvancedSkills.Name(order));

        internal int AttackAidDamageFor(AdvancedSkill order)
        {
            int damage = AllyDamage + (order == AdvancedSkill.PressTheAttack ? 1 : 0);
            return System.Math.Min(EnemyHealth, SpiritResists ? (damage + 1) / 2 : damage);
        }
        internal void DeclineAidRescue()
        {
            rescueOffered = false;
            tableAidOrder = AdvancedSkill.None;
        }
    }
}
