using System;
using System.Collections.Generic;
using System.Drawing;

namespace PolymorphicCombatArena.Models
{
    public class Mage : Combatant
    {
        public int Mana { get; set; }
        public int MaxMana { get; set; } = 100;
        public int ManaRegen { get; set; } = 3;

        public Mage(string name, int maxHp, int attackPower, int defense, float speed, PointF position, Color themeColor)
            : base(name, maxHp, attackPower, defense, speed, position, themeColor)
        {
            Mana = MaxMana;
        }

        // Polymorphic damage modification: Mages use Mana Shield to absorb 50% of damage
        public override void TakeDamage(int damage, string source, List<string> combatLog)
        {
            int baseDamage = Math.Max(1, damage - Defense);
            int absorbed = 0;

            if (Mana > 0)
            {
                int potentialAbsorption = baseDamage / 2;
                int manaCost = potentialAbsorption; // 1 mana per 1 point of damage absorbed

                if (Mana >= manaCost)
                {
                    absorbed = potentialAbsorption;
                    Mana -= manaCost;
                }
                else
                {
                    absorbed = Mana;
                    Mana = 0;
                }
            }

            int finalDamage = baseDamage - absorbed;
            Hp = Math.Max(0, Hp - finalDamage);
            DamageTaken += finalDamage;
            
            TriggerFlash(Color.Cyan, 8);
            if (absorbed > 0)
            {
                combatLog.Add($"{Name}'s Mana Shield absorbed {absorbed} damage (Mana left: {Mana}). Took {finalDamage} HP damage from {source}. (HP: {Hp}/{MaxHp})");
            }
            else
            {
                combatLog.Add($"{Name} (Mage) took {finalDamage} damage from {source}. (HP: {Hp}/{MaxHp})");
            }
        }

        public override void Draw(Graphics g)
        {
            // Draw a magical runic outline in blue/cyan
            using (Pen pen = new Pen(Color.FromArgb(140, 0, 200, 255), 2))
            {
                pen.DashStyle = System.Drawing.Drawing2D.DashStyle.DashDot;
                g.DrawEllipse(pen, Position.X - 24, Position.Y - 24, 48, 48);
            }

            // Draw a tiny mana indicator below the combatant
            using (Brush brush = new SolidBrush(Color.FromArgb(200, 0, 100, 255)))
            {
                float manaPct = (float)Mana / MaxMana;
                g.FillRectangle(brush, Position.X - 16, Position.Y + 20, 32 * manaPct, 4);
                g.DrawRectangle(Pens.Gray, Position.X - 16, Position.Y + 20, 32, 4);
            }

            base.Draw(g);
        }

        public override void ExecuteAction(List<Combatant> activeCombatants, List<string> combatLog)
        {
            // Regenerate mana
            Mana = Math.Min(MaxMana, Mana + ManaRegen);

            // Base mage behavior: ranged targeting
            var target = FindClosestEnemy(activeCombatants);
            if (target != null)
            {
                CurrentTarget = target;
                float distance = DistanceTo(target);

                if (distance <= 150) // Ranged attack distance
                {
                    // Basic magic missile
                    LastAction = $"Cast Missile on {target.Name}";
                    int damage = AttackPower;
                    combatLog.Add($"{Name} fires an Energy Missile at {target.Name}!");
                    target.TakeDamage(damage, Name, combatLog);
                }
                else
                {
                    // Move slightly closer or kite
                    TargetPosition = new PointF(
                        Position.X + (target.Position.X - Position.X) * 0.1f,
                        Position.Y + (target.Position.Y - Position.Y) * 0.1f
                    );
                    MoveTowardsTarget(0.016f);
                    LastAction = $"Positioning vs {target.Name}";
                }
            }
            else
            {
                LastAction = "Standing Idle";
            }
        }
    }
}
