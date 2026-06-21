using System;
using System.Collections.Generic;
using System.Drawing;

namespace PolymorphicCombatArena.Models
{
    public class Knight : Warrior
    {
        public double ShieldBlockChance { get; set; } = 0.35; // 35% block chance
        private int _shieldBashCooldown = 0;

        public Knight(string name, PointF position)
            : base(name, 150, 18, 8, 2.5f, position, Color.SteelBlue)
        {
        }

        // Polymorphic override: Knight has a chance to block the attack entirely with his shield
        public override void TakeDamage(int damage, string source, List<string> combatLog)
        {
            if (!IsDead && Rand.NextDouble() < ShieldBlockChance)
            {
                AttacksBlocked++;
                TriggerFlash(Color.LightSkyBlue, 6);
                combatLog.Add($"{Name} BLOCKED the attack from {source} with their shield!");
                return;
            }

            // If not blocked, let base Warrior process damage (armor reduction + defense)
            base.TakeDamage(damage, source, combatLog);
        }

        public override void ExecuteAction(List<Combatant> activeCombatants, List<string> combatLog)
        {
            if (IsStunned)
            {
                StunTicks--;
                LastAction = "Stunned";
                return;
            }

            if (_shieldBashCooldown > 0)
            {
                _shieldBashCooldown--;
            }

            var target = FindClosestEnemy(activeCombatants);
            if (target != null)
            {
                CurrentTarget = target;
                float distance = DistanceTo(target);

                if (distance <= 40)
                {
                    if (_shieldBashCooldown == 0)
                    {
                        // Shield Bash
                        LastAction = $"Shield Bashed {target.Name}";
                        int damage = AttackPower + 5;
                        combatLog.Add($"{Name} delivers a SHIELD BASH to {target.Name}, dealing {damage} damage and STUNNING them!");
                        target.TakeDamage(damage, Name, combatLog);
                        target.StunTicks = 90; // Stun for 1.5 seconds (at ~60 updates/sec)
                        _shieldBashCooldown = 180; // 3 seconds cooldown
                    }
                    else
                    {
                        // Regular sword slash
                        LastAction = $"Slash {target.Name}";
                        int damage = AttackPower;
                        combatLog.Add($"{Name} slashes {target.Name} with a broadsword!");
                        target.TakeDamage(damage, Name, combatLog);
                    }
                }
                else
                {
                    // Move closer
                    TargetPosition = target.Position;
                    MoveTowardsTarget(0.016f);
                    LastAction = $"Chasing {target.Name}";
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

            // Draw a shiny silver shield emblem inside the knight's circle
            using (Brush shieldBrush = new SolidBrush(Color.FromArgb(180, 220, 220, 220)))
            {
                PointF[] shieldPoints = new PointF[]
                {
                    new PointF(Position.X - 8, Position.Y - 8),
                    new PointF(Position.X + 8, Position.Y - 8),
                    new PointF(Position.X + 8, Position.Y + 2),
                    new PointF(Position.X, Position.Y + 10),
                    new PointF(Position.X - 8, Position.Y + 2)
                };
                g.FillPolygon(shieldBrush, shieldPoints);
                g.DrawPolygon(Pens.DarkSlateGray, shieldPoints);
            }
        }
    }
}
