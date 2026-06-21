using System;
using System.Collections.Generic;
using System.Drawing;

namespace PolymorphicCombatArena.Models
{
    public class Assassin : Rogue
    {
        private int _shadowBlinkCooldown = 0;

        public Assassin(string name, PointF position)
            : base(name, 95, 26, 3, 4.0f, position, Color.DarkViolet)
        {
            EvasionRate = 0.30; // 30% dodge
            CritChance = 0.45;  // 45% critical strike chance
        }

        public override void ExecuteAction(List<Combatant> activeCombatants, List<string> combatLog)
        {
            if (IsStunned)
            {
                StunTicks--;
                LastAction = "Stunned";
                return;
            }

            if (_shadowBlinkCooldown > 0)
            {
                _shadowBlinkCooldown--;
            }

            var target = FindClosestEnemy(activeCombatants);
            if (target != null)
            {
                CurrentTarget = target;
                float distance = DistanceTo(target);

                if (distance > 50 && distance <= 180 && _shadowBlinkCooldown == 0)
                {
                    // Shadow Blink behind target
                    _shadowBlinkCooldown = 240; // 4 seconds cooldown
                    LastAction = $"Blinked behind {target.Name}";
                    
                    combatLog.Add($"{Name} triggers SHADOW BLINK, vanishing and reappearing behind {target.Name}!");
                    
                    // Teleport behind target
                    float angle = (float)Math.Atan2(Position.Y - target.Position.Y, Position.X - target.Position.X);
                    Position = new PointF(
                        target.Position.X + (float)Math.Cos(angle) * 30,
                        target.Position.Y + (float)Math.Sin(angle) * 30
                    );
                    
                    TriggerFlash(Color.MediumPurple, 6);

                    // Execute strike with guaranteed critical hit
                    int damage = (int)(AttackPower * 1.6f);
                    combatLog.Add($"{Name} strikes from the shadows, applying poison and dealing {damage} critical damage!");
                    target.TakeDamage(damage, Name, combatLog);
                    target.PoisonTicks = 180; // 3 seconds poison dot
                }
                else if (distance <= 45)
                {
                    // Regular strike
                    LastAction = $"Poison dagger at {target.Name}";
                    bool isCrit = Rand.NextDouble() < CritChance;
                    int damage = isCrit ? (int)(AttackPower * 1.8f) : AttackPower;

                    combatLog.Add($"{Name} stabs {target.Name}{(isCrit ? " in a VITAL SPOT!" : "!")}");
                    target.TakeDamage(damage, Name, combatLog);
                    
                    // 50% chance to apply poison
                    if (Rand.NextDouble() < 0.5)
                    {
                        target.PoisonTicks = 120; // 2 seconds poison
                        combatLog.Add($"{target.Name} was poisoned by the blades!");
                    }
                }
                else
                {
                    // Move closer (Assassin has high movement speed)
                    TargetPosition = target.Position;
                    MoveTowardsTarget(0.016f);
                    LastAction = $"Stalking {target.Name}";
                }
            }
            else
            {
                LastAction = "Standing Idle";
            }
        }

        public override void Draw(Graphics g)
        {
            // Draw a purple misty shroud representing stealth
            using (Brush shadowBrush = new SolidBrush(Color.FromArgb(40, 75, 0, 130)))
            using (Pen shadowPen = new Pen(Color.FromArgb(120, 138, 43, 226), 1.5f))
            {
                g.FillEllipse(shadowBrush, Position.X - 22, Position.Y - 22, 44, 44);
                g.DrawEllipse(shadowPen, Position.X - 22, Position.Y - 22, 44, 44);
            }

            base.Draw(g);
        }
    }
}
