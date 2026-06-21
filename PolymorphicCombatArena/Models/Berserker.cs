using System;
using System.Collections.Generic;
using System.Drawing;

namespace PolymorphicCombatArena.Models
{
    public class Berserker : Warrior
    {
        public Berserker(string name, PointF position)
            : base(name, 120, 22, 4, 3.5f, position, Color.Crimson)
        {
        }

        public override void ExecuteAction(List<Combatant> activeCombatants, List<string> combatLog)
        {
            if (IsStunned)
            {
                StunTicks--;
                LastAction = "Stunned";
                return;
            }

            var target = FindClosestEnemy(activeCombatants);
            if (target != null)
            {
                CurrentTarget = target;
                float distance = DistanceTo(target);

                if (distance <= 40)
                {
                    // Calculate fury multiplier: lower HP = higher damage
                    float hpPercent = (float)Hp / MaxHp;
                    float furyMultiplier = 1.0f + (1.0f - hpPercent) * 1.5f; // Up to 2.5x damage at 0 HP
                    
                    int damage = (int)(AttackPower * furyMultiplier);
                    int selfDamage = (int)(damage * 0.15f); // 15% self recoil damage

                    LastAction = $"Reckless Strike {target.Name}";
                    combatLog.Add($"{Name} triggers RECKLESS STRIKE (Fury: {furyMultiplier:F1}x) on {target.Name}!");
                    
                    target.TakeDamage(damage, Name, combatLog);

                    // Apply self damage (ensuring we don't accidentally suicide unless extreme)
                    int finalSelfDamage = Math.Min(Hp - 1, selfDamage);
                    if (finalSelfDamage > 0)
                    {
                        Hp -= finalSelfDamage;
                        TriggerFlash(Color.DarkRed, 4);
                        combatLog.Add($"{Name} takes {finalSelfDamage} self-inflicted recoil damage!");
                    }
                }
                else
                {
                    // Move closer (faster than Knights)
                    TargetPosition = target.Position;
                    MoveTowardsTarget(0.016f);
                    LastAction = $"Rushing {target.Name}";
                }
            }
            else
            {
                LastAction = "Standing Idle";
            }
        }

        public override void Draw(Graphics g)
        {
            base.Draw(g);

            // Draw aggressive spikes or a rage circle based on how low health is
            float hpPercent = (float)Hp / MaxHp;
            int alpha = (int)((1.0f - hpPercent) * 200); // More visible when low HP
            
            if (alpha > 50)
            {
                using (Pen ragePen = new Pen(Color.FromArgb(alpha, 255, 0, 0), 2))
                {
                    g.DrawEllipse(ragePen, Position.X - 20, Position.Y - 20, 40, 40);
                    
                    // Draw mini rage lines
                    g.DrawLine(ragePen, Position.X - 25, Position.Y, Position.X - 18, Position.Y);
                    g.DrawLine(ragePen, Position.X + 18, Position.Y, Position.X + 25, Position.Y);
                    g.DrawLine(ragePen, Position.X, Position.Y - 25, Position.X, Position.Y - 18);
                    g.DrawLine(ragePen, Position.X, Position.Y + 18, Position.X, Position.Y + 25);
                }
            }
        }
    }
}
