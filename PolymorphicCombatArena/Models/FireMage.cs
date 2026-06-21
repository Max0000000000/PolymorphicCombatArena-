using System;
using System.Collections.Generic;
using System.Drawing;

namespace PolymorphicCombatArena.Models
{
    public class FireMage : Mage
    {
        private int _fireballCooldown = 0;

        public FireMage(string name, PointF position)
            : base(name, 90, 24, 3, 2.0f, position, Color.OrangeRed)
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

            // Regenerate mana
            Mana = Math.Min(MaxMana, Mana + ManaRegen);

            if (_fireballCooldown > 0)
            {
                _fireballCooldown--;
            }

            var target = FindClosestEnemy(activeCombatants);
            if (target != null)
            {
                CurrentTarget = target;
                float distance = DistanceTo(target);

                if (distance <= 180)
                {
                    if (_fireballCooldown == 0 && Mana >= 25)
                    {
                        // Cast Fireball (Pyrokinesis)
                        Mana -= 25;
                        _fireballCooldown = 180; // 3 seconds cooldown
                        LastAction = $"Cast Pyrokinesis on {target.Name}";
                        
                        combatLog.Add($"{Name} casts PYROKINESIS at {target.Name}! A huge fireball explodes!");

                        // Deal direct damage
                        int directDamage = (int)(AttackPower * 1.5f);
                        target.TakeDamage(directDamage, Name, combatLog);
                        target.BurnTicks = 180; // 3 seconds dot

                        // Deal splash damage to nearby enemies
                        foreach (var other in activeCombatants)
                        {
                            if (other != this && other != target && !other.IsDead)
                            {
                                float distToTarget = target.DistanceTo(other);
                                if (distToTarget <= 80)
                                {
                                    int splashDamage = directDamage / 2;
                                    combatLog.Add($"{other.Name} caught in the splash zone, taking {splashDamage} damage!");
                                    other.TakeDamage(splashDamage, Name, combatLog);
                                    other.BurnTicks = 120; // 2 seconds dot
                                }
                            }
                        }
                    }
                    else
                    {
                        // Basic fire bolt
                        LastAction = $"Cast Firebolt on {target.Name}";
                        int damage = (int)(AttackPower * 0.8f);
                        combatLog.Add($"{Name} shoots a Firebolt at {target.Name}.");
                        target.TakeDamage(damage, Name, combatLog);
                        
                        // Small chance to ignite on basic attack
                        if (Rand.NextDouble() < 0.3)
                        {
                            target.BurnTicks = 60; // 1 second ignite
                            combatLog.Add($"{target.Name} was ignited by the firebolt!");
                        }
                    }
                }
                else
                {
                    // Move closer
                    TargetPosition = target.Position;
                    MoveTowardsTarget(0.016f);
                    LastAction = $"Moving to range of {target.Name}";
                }
            }
            else
            {
                LastAction = "Standing Idle";
            }
        }

        public override void Draw(Graphics g)
        {
            // Draw a flickering orange fire shield
            int sizeOffset = Rand.Next(1, 4);
            using (Brush fireBrush = new SolidBrush(Color.FromArgb(50, 255, 140, 0)))
            using (Pen firePen = new Pen(Color.FromArgb(160, 255, 69, 0), 2))
            {
                g.FillEllipse(fireBrush, Position.X - (18 + sizeOffset), Position.Y - (18 + sizeOffset), 36 + sizeOffset * 2, 36 + sizeOffset * 2);
                g.DrawEllipse(firePen, Position.X - (18 + sizeOffset), Position.Y - (18 + sizeOffset), 36 + sizeOffset * 2, 36 + sizeOffset * 2);
            }

            base.Draw(g);
        }
    }
}
