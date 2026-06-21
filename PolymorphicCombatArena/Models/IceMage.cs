using System;
using System.Collections.Generic;
using System.Drawing;

namespace PolymorphicCombatArena.Models
{
    public class IceMage : Mage
    {
        private int _frostbiteCooldown = 0;
        private float _rotationAngle = 0;

        public IceMage(string name, PointF position)
            : base(name, 100, 18, 5, 2.2f, position, Color.DeepSkyBlue)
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

            if (_frostbiteCooldown > 0)
            {
                _frostbiteCooldown--;
            }

            var target = FindClosestEnemy(activeCombatants);
            if (target != null)
            {
                CurrentTarget = target;
                float distance = DistanceTo(target);

                if (distance <= 170)
                {
                    if (_frostbiteCooldown == 0 && Mana >= 20)
                    {
                        // Cast Frostbite
                        Mana -= 20;
                        _frostbiteCooldown = 150; // 2.5 seconds cooldown
                        LastAction = $"Cast Frostbite on {target.Name}";
                        
                        combatLog.Add($"{Name} casts FROSTBITE on {target.Name}! Ice spikes lock their feet!");

                        int damage = (int)(AttackPower * 1.3f);
                        target.TakeDamage(damage, Name, combatLog);
                        
                        // Chill target (slow down significantly)
                        target.ChillTicks = 240; // 4 seconds slow
                        
                        // Stun briefly due to freeze
                        target.StunTicks = 45; // 0.75 second freeze stun
                    }
                    else
                    {
                        // Basic frost bolt
                        LastAction = $"Cast Frostbolt on {target.Name}";
                        int damage = (int)(AttackPower * 0.75f);
                        combatLog.Add($"{Name} shoots a Frostbolt at {target.Name}.");
                        target.TakeDamage(damage, Name, combatLog);
                        
                        // Chill target
                        target.ChillTicks = 90; // 1.5 seconds chill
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
            // Draw rotating frosty crystals around the Ice Mage
            _rotationAngle += 4f; // Rotate angle every frame
            if (_rotationAngle >= 360f) _rotationAngle = 0;

            using (Pen frostPen = new Pen(Color.FromArgb(160, 135, 206, 250), 2))
            {
                // Create a rotation matrix overlay
                var state = g.Save();
                g.TranslateTransform(Position.X, Position.Y);
                g.RotateTransform(_rotationAngle);

                // Draw snowflake-like cross
                g.DrawLine(frostPen, -20, 0, 20, 0);
                g.DrawLine(frostPen, 0, -20, 0, 20);
                
                // Draw small diamonds on the edges
                g.DrawRectangle(frostPen, -22, -2, 4, 4);
                g.DrawRectangle(frostPen, 18, -2, 4, 4);
                g.DrawRectangle(frostPen, -2, -22, 4, 4);
                g.DrawRectangle(frostPen, -2, 18, 4, 4);

                g.Restore(state);
            }

            base.Draw(g);
        }
    }
}
