using System.Text;
using H = InvisibleWars.HeroOccupation;
using S = InvisibleWars.TriviaBattle.Tactical.Skill;
using T = InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static void ReferenceAbility(StringBuilder text, int level, int unlock, string name, int? faith, string detail)
        {
            string cost = faith.HasValue ? $" · {faith} Faith" : "";
            string access = level < unlock ? " · Locked" : "";
            CharacterRow(text, $"{name}{cost} · Lv {unlock}{access}", detail);
        }

        private static void AppendFormationAbilities(StringBuilder text, H hero, int level, AdvancedSkill first)
        {
            void Row(int unlock, string name, int? faith, string detail) =>
                ReferenceAbility(text, level, unlock, name, faith, detail);

            foreach (var technique in FormationTechniques(hero))
            {
                var name = technique == S.Trap ? "Swinging Log" : technique.ToString();
                Row(1, name, ruleset.TechniqueCost(technique), FormationHint(technique) +
                    (technique == S.Flurry ? " Unavailable against a chapter boss." : ""));
            }

            if (hero == H.BibleScholar)
            {
                Row(1, "Small backpack", null,
                    $"Starts equipped. Adds {TreasureInventory.ExtraBackpackSlots(BackpackTier.Small)} regular item slots and {TreasureInventory.ScholarBackpackTreasureSlots} treasure slot. Larger packs retain the treasure slot. Backpack defense unlocks at level 6.");
                var chains = T.JudgmentData.Load();
                Row(chains.level, "Chains of Judgment", chains.faith,
                    $"Requires free Elior. Holds up to {chains.targets} foes. A held enemy loses its next attack and takes 1 direct damage for each held turn. Free supports may cleanse. Cooldown {chains.cooldown} rounds.");
                Row(chains.level, "Release Chains", 0, "Ends Elior’s active chains early so he can act again. Uses no question.");
            }

            if (hero == H.Minister)
                Row(1, "Cast Out", T.CastOutCost, "Bind a possessed enemy or unclean spirit and one neighbor for two phases. A critical extends it to three. Fallen angels are immune. Cooldown four rounds.");

            if (hero == H.ProdigalSon)
            {
                Row(1, "Shield Bearer", 1, "Call on Shield Bearer to defend against the selected incoming attack when Shield is absent.");
                Row(5, "Disrupting Blow", 2, "On a hit remove up to 2 personal Fear. Unlocks at 5 on the offensive path and 10 if Hold the Line was chosen first.");
            }

            if (hero != H.Psalmist)
            {
                var power = TriviaBattle.PowerStrikeFor(hero);
                int unlock = hero == H.Minister ? 10 : hero == H.ProdigalSon && first != AdvancedSkill.HoldTheLine ? 8 : hero == H.ProdigalSon ? 10 : 5;
                string description = hero == H.FutureWarrior
                    ? "Attack one foe through Guard, Soak, evasion, cover and Dark Shield. Add 4 to 7 damage."
                    : power.Description;
                if (hero == H.ProdigalSon)
                    description += " Unlocks at 8 on the offensive path and 10 if Hold the Line was chosen first.";
                Row(unlock, power.Name, power.Cost, description);
            }

            if (hero != H.BibleScholar)
            {
                var defense = TriviaBattle.PowerDefenseFor(hero, level);
                int unlock = hero == H.Psalmist ? 1 : hero == H.ProdigalSon && first != AdvancedSkill.HoldTheLine ? 10 : 5;
                Row(unlock, defense.Name, defense.Cost, defense.Description +
                    (hero == H.ProdigalSon ? " Unlocks at 5 if Hold the Line was chosen first and at 10 on the offensive path." : ""));
            }

            if (hero == H.Psalmist)
            {
                Row(1, "Graceful Dodge / Discord", 0, "Dodge eligible attacks or parry the selected melee attack.");
                Row(1, "Refrain", 3, "Defensive counterattack. Use it when you can afford the incoming damage.");
            }
        }

        private static void AppendWatchmanAbilities(StringBuilder text, int level)
        {
            void Row(int unlock, string name, int? faith, string detail) =>
                ReferenceAbility(text, level, unlock, name, faith, detail);

            Row(1, "Hook Strike", 0, "A successful physical hit spends whole Burden on the primary target. Critical hits do not multiply stored damage.");
            Row(1, "Power Punch Block / Dodge", 0, "Use the normal defense calculation with one shared question. The punch animation depicts the actual interception.");
            Row(1, "Burden Bearer", null, "Store half of active damage prevention on a correct defense. Capacity is 3/4/5/6 at levels 1/5/9/13. Each whole Burden absorbs 1 damage per direct hit, up to 3. This Soak does not generate charge.");
            Row(1, "Conviction", null, "Correct defenses, completely stopped enemy phases and successful interrupts can earn links. Gain up to two per round. At four links, absorb 1 damage per enemy phase.");
            Row(1, "Hold Ground", 0, "Give up your attack without a question. Repeat below full Burden. Repeats earn only Burden until a physical hit. A wrong attack answer pauses defensive income until a physical hit or a legal Hold.");
            Row(1, "Stand Firm", 2, "Block and counter the selected attacker.");
            Row(2, "Altar Call", 3, "Answer correctly and roll to pull the enemy. Lower enemy HP and whole Burden improve the odds. Commit Faith and Burden on the attempt. Gain 1 Burden if the slam damages a survivor and the chain is active.");
            Row(3, "Watchman’s Warning", 3, "Answer correctly for 3 enemy phases. Correct defenses lower enemy Strike by 1. Absorb 1 damage per phase even on a miss, or 2 at 3+ links. Shared with the altar. Recasting refreshes it.");
            Row(4, "Going Live", 4, "Hook, then gain extra damage and eligible Faith for three rounds. Mistakes shorten it.");
            Row(5, "Mighty Man of Valor", 5, "6 base damage solo or 5 primary and 3 secondary. Each eligible survivor can lose one action. Base stun odds by rank are 60/40/20/5%. Difficulty, level and resistance modify the displayed chances.");
            Row(6, "Greater Stand Firm", 2, "Stopping the selected attack completely adds 1 damage to its counter.");
            Row(7, "Wrecking Ball", 6, "Deal 3/4/5/6 base damage and 1/2/3/4 to one adjacent enemy from Easy to Very Hard. At 3+ links, ignore 1 Guard for this hit check only (minimum 1).");
            Row(8, "Unshakeable", 0, "Spend five Conviction for up to 8 damage prevention across the defense. Return up to 4 to each source.");
            Row(9, "Gates of Gaza", 6, "Barricade protects Drubles and an active altar with 10 shared HP for three phases. Hurl strikes two enemies and removes temporary wards.");
            Row(10, "Pillars of Strength", 7, "Strike up to four foes, break wards and check stun resistance. Three-round cooldown.");
            Row(11, "Iron Grip", null, "Resist certain physical control effects. Four links improve that resistance.");
            Row(12, "Sixth Conviction link", null, "Increase maximum Conviction to six.");
            Row(13, "Second Wind", 6, "Reserve current and maximum Faith. Keep the offensive chain charge and store half of active prevention as healing. One deposit per defense, two between landed physical attacks. Release at 3 whole HP, once per battle.");
            Row(14, "Greater Altar Call", 3, "Gain 10 percentage points to pull and guarantee the pull at 25% target HP or lower after a correct answer. A killing blow restores 1 Faith.");
            Row(15, "The Spirit of the Lord", 12, "Spend five Conviction for three empowered attacks and defenses. Hook gains damage and bypasses Guard. Reduce physical damage taken. Once per battle.");
        }

        private static string HeroGuide(H hero)
        {
            var text = new StringBuilder();
            CharacterRow(text, "How to play", hero switch
            {
                H.FutureWarrior => "Use the sword and shield to handle incoming pressure. Use Sword of Truth against high Guard or evasive enemies, and Cleave when two targets stand together. Save Lay on Hands for a meaningful recovery.",
                H.ProdigalSon => "Remove one threat quickly. Direct Azriel at a priority target and use Shamar to cover vulnerable allies. Use Team Up for a burst and Flurry when it can clear or soften two targets.",
                H.Archaeologist => "Use the decoy to create space, then set Swinging Log against a group. Guided Survey helps when you need an easier answer. Expose Weakness handles high Guard. Losing a few supplies can be worth landing Improvised Weapon at the right moment.",
                H.Minister => "Keep enough Faith to heal after taking damage. Rebuke Darkness is strongest against several dark foes. Use Cast Out to neutralize an eligible threat and check that your recovery is ready before attempting a long fight.",
                H.BibleScholar => "Use Elior to control a dangerous formation. Keep an eye on enemy supports, which can cleanse your chains. Save Word of Power for a priority target and use Call Fire Down when you need pressure across the formation.",
                H.Psalmist => "Build Crescendo with consistent answers. Use Refuge under heavy pressure and Judgment when several enemies remain. At five notes, Grand Finale can clear weakened enemies and return Faith. Choose the song that helps the current fight most.",
                _ => "Use Hold Ground with a good defense to build Burden when you can afford another enemy phase. Release it early if Hook Strike can take out a threat. Use Altar Call on a weakened target. Keep enough Faith for Stand Firm or redirect your defenses into Second Wind when wounded."
            });

            if (hero == H.Watchman)
            {
                AppendWatchmanAbilities(text, 15);
                return text.ToString();
            }

            if (hero == H.Psalmist)
            {
                CharacterRow(text, "Resonance", "A ranged lyre attack. Two Crescendo notes add damage. Greater Resonance at 11 improves it.");
                CharacterRow(text, "Crescendo", Psalmist.Passives);
                foreach (var song in Psalmist.Songs)
                    ReferenceAbility(text, 15, song.Level, song.Name, song.Cost, song.Hint + (song.Wait > 0 ? $" Cooldown {song.Wait} rounds." : ""));
                foreach (int level in new[] { 3, 4, 7, 9, 11, 13, 14 })
                    CharacterRow(text, $"Level {level}", Psalmist.Growth[level]);
                CharacterRow(text, "Divine Reprisal · Lv 6", "Absorb four damage with Refuge to empower your next Resonance.");
            }
            else
            {
                var advanced = AdvancedSkills.For(hero);
                CharacterRow(text, "Advanced training · Lv 2 and 4", "Choose one at level 2. The other arrives at level 4.");
                foreach (var skill in new[] { advanced.First, advanced.Second })
                    if (skill != AdvancedSkill.None)
                        CharacterRow(text, AdvancedSkills.Name(skill), AdvancedSkills.Description(skill));

                for (int slot = 1; slot <= HeroOccupations.ActionCount(hero, 15); slot++)
                {
                    var ability = HeroOccupations.Action(hero, slot, 15);
                    int unlock = hero == H.ProdigalSon ? (slot == 1 ? 2 : 4) : hero == H.BibleScholar && slot == 3 ? 4 : 1;
                    ReferenceAbility(text, 15, unlock, ability.Name, ability.Cost, ability.Description);
                }

                if (hero is H.FutureWarrior or H.Archaeologist or H.Minister)
                {
                    var master = HeroOccupations.MasterAbility(hero);
                    ReferenceAbility(text, 15, 3, master.Name, master.Cost, master.Description);
                }

                switch (hero)
                {
                    case H.FutureWarrior:
                        CharacterRow(text, "Shield of Faith", "Spend 1 Faith in formation combat to protect against incoming damage on a correct defense.");
                        CharacterRow(text, "Double Strike · Lv 2 / 6", "Reserve 8 maximum Faith for a follow-up at level 2. At level 6, watch for readiness, then spend 8 Faith on the extra strike.");
                        break;
                    case H.ProdigalSon:
                        CharacterRow(text, "Traveling angels", "Give Azriel attack orders and assign Shamar to protect a target. Press the Attack and Hold the Line improve their orders as you train.");
                        break;
                    case H.Archaeologist:
                        CharacterRow(text, "Fieldcraft · Lv 1 / 4", "Deploy a decoy and reserve Faith. Improved Fieldcraft adds armor to the decoy; when it breaks, wait for rebuilding.");
                        CharacterRow(text, "Expose Weakness II · Lv 6", "With readiness, spend 5 Faith to bypass Guard and add 4 damage.");
                        CharacterRow(text, "Eye for Stone", "Searching can yield Fieldstones, which can become ammunition for Improvised Weapon.");
                        break;
                    case H.Minister:
                        CharacterRow(text, "Divine Intervention / Resurrection", "Divine Intervention can save you from a lethal hit. From level 6, Resurrection may restore you at full HP at the cost of Faith and carried items.");
                        break;
                    case H.BibleScholar:
                        CharacterRow(text, "Steady Mind", "Reinforce Staff Block. Improves at level 2.");
                        CharacterRow(text, "Discernment · Lv 1 / 7", "May narrow the choices on Hard or Very Hard. Discernment II further reduces the choices at level 7.");
                        CharacterRow(text, "Consuming Fire", Brimstone.Rules.Passive);
                        break;
                }
            }

            AppendFormationAbilities(text, hero, 15, AdvancedSkill.None);
            return text.ToString();
        }
    }
}
