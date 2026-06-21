using System;
using System.Collections.Generic;
using System.Drawing;

namespace PolymorphicCombatArena.Models
{
    public class Warrior : Combatant
    {
        public int ArmorRating { get; set; } = 5;

        public Warrior(string name, int maxHp, int attackPower, int defense, float speed, PointF position, Color themeColor)
            : base(name, maxHp, attackPower, defense, speed, position, themeColor)
        {
        }

        // Polymorphic damage modification: Warriors reduce incoming damage by their armor rating
        public override void TakeDamage(int damage, string source, List<string> combatLog)
        {
            int blockedByArmor = ArmorRating;
            int finalDamage = Math.Max(1, damage - Defense - blockedByArmor);
            
            Hp = Math.Max(0, Hp - finalDamage);
            DamageTaken += finalDamage;
            
            TriggerFlash(Color.OrangeRed, 8);
            combatLog.Add($"{Name} (Warrior) blocked {blockedByArmor} with armor and took {finalDamage} damage from {source}. (HP: {Hp}/{MaxHp})");
        }

        public override void Draw(Graphics g)
        {
            // Draw a subtle metallic circular shield outline behind the warrior
            using (Pen pen = new Pen(Color.FromArgb(120, 192, 192, 192), 3))
            {
                g.DrawEllipse(pen, Position.X - 22, Position.Y - 22, 44, 44);
            }

            base.Draw(g);
        }

        public override void ExecuteAction(List<Combatant> activeCombatants, List<string> combatLog)
        {
            // Base warrior action: Find nearest and move towards them to attack
            var target = FindClosestEnemy(activeCombatants);
            if (target != null)
            {
                CurrentTarget = target;
                float distance = DistanceTo(target);

                if (distance <= 40)
                {
                    // Attack
                    LastAction = $"Attacked {target.Name}";
                    int damage = AttackPower;
                    combatLog.Add($"{Name} swung a weapon at {target.Name}!");
                    target.TakeDamage(damage, Name, combatLog);
                }
                else
                {
                    // Move
                    TargetPosition = target.Position;
                    MoveTowardsTarget(0.016f); // Move frame step
                    LastAction = $"Chasing {target.Name}";
                }
            }
            else
            {
                LastAction = "Standing Idle";
            }
        }
    }
}
