using System;
using System.Collections.Generic;
using System.Drawing;

namespace PolymorphicCombatArena.Models
{
    public class Rogue : Combatant
    {
        public double EvasionRate { get; set; } = 0.25; // 25% base dodge chance
        public double CritChance { get; set; } = 0.30;  // 30% critical strike chance

        public Rogue(string name, int maxHp, int attackPower, int defense, float speed, PointF position, Color themeColor)
            : base(name, maxHp, attackPower, defense, speed, position, themeColor)
        {
        }

        // Polymorphic damage modification: Rogues can evade attacks entirely
        public override void TakeDamage(int damage, string source, List<string> combatLog)
        {
            if (Rand.NextDouble() < EvasionRate)
            {
                AttacksEvaded++;
                TriggerFlash(Color.Yellow, 6);
                combatLog.Add($"{Name} EVADED the attack from {source}!");
                return;
            }

            int finalDamage = Math.Max(1, damage - Defense);
            Hp = Math.Max(0, Hp - finalDamage);
            DamageTaken += finalDamage;
            
            TriggerFlash(Color.Purple, 8);
            combatLog.Add($"{Name} (Rogue) hit for {finalDamage} damage by {source}. (HP: {Hp}/{MaxHp})");
        }

        public override void Draw(Graphics g)
        {
            // Draw a faint purple ring of speed / shadow aura around the Rogue
            using (Pen pen = new Pen(Color.FromArgb(120, 186, 85, 211), 2))
            {
                g.DrawEllipse(pen, Position.X - 20, Position.Y - 20, 40, 40);
            }

            base.Draw(g);
        }

        public override void ExecuteAction(List<Combatant> activeCombatants, List<string> combatLog)
        {
            // Base rogue behavior: move behind closest enemy and attack
            var target = FindClosestEnemy(activeCombatants);
            if (target != null)
            {
                CurrentTarget = target;
                float distance = DistanceTo(target);

                if (distance <= 45)
                {
                    LastAction = $"Stabbed {target.Name}";
                    bool isCrit = Rand.NextDouble() < CritChance;
                    int baseDamage = AttackPower;
                    int finalDamage = isCrit ? (int)(baseDamage * 1.8) : baseDamage;

                    combatLog.Add($"{Name} strikes {target.Name}{(isCrit ? " with a CRITICAL HIT!" : "!")}");
                    target.TakeDamage(finalDamage, Name, combatLog);
                }
                else
                {
                    // Sneak quickly towards target
                    TargetPosition = target.Position;
                    MoveTowardsTarget(0.016f);
                    LastAction = $"Sneaking to {target.Name}";
                }
            }
            else
            {
                LastAction = "Standing Idle";
            }
        }
    }
}
