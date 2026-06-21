using System;
using System.Collections.Generic;
using System.Drawing;

namespace PolymorphicCombatArena.Models
{
    public class Trickster : Rogue
    {
        public bool HasDecoy { get; set; } = false;
        private int _swapCooldown = 0;

        public Trickster(string name, PointF position)
            : base(name, 110, 16, 4, 3.2f, position, Color.MediumVioletRed)
        {
            EvasionRate = 0.35; // 35% base evasion
            CritChance = 0.20;  // 20% crit
        }

        // Polymorphic damage: Tricksters can evade AND consume a Decoy shield
        public override void TakeDamage(int damage, string source, List<string> combatLog)
        {
            if (HasDecoy)
            {
                HasDecoy = false;
                TriggerFlash(Color.Magenta, 6);
                combatLog.Add($"{Name}'s Decoy absorbed the blow from {source}! Decoy shattered!");
                return;
            }

            if (Rand.NextDouble() < EvasionRate)
            {
                AttacksEvaded++;
                HasDecoy = true; // Spawn decoy on dodge!
                TriggerFlash(Color.HotPink, 8);
                combatLog.Add($"{Name} DODGED the attack from {source} and left behind a holographic DECOY!");
                return;
            }

            // Normal damage calculation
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

            if (_swapCooldown > 0)
            {
                _swapCooldown--;
            }

            var target = FindClosestEnemy(activeCombatants);
            if (target != null)
            {
                CurrentTarget = target;
                float distance = DistanceTo(target);

                if (distance > 60 && distance <= 180 && _swapCooldown == 0)
                {
                    // Swap Illusion
                    _swapCooldown = 240; // 4 seconds cooldown
                    LastAction = $"Swapped with {target.Name}";
                    
                    combatLog.Add($"{Name} uses SWAP ILLUSION, switching positions with {target.Name}!");
                    
                    // Swap positions
                    PointF tempPos = Position;
                    Position = target.Position;
                    target.Position = tempPos;

                    // Stun the swapped target for a split second due to disorientation
                    target.StunTicks = 30; // 0.5s stun
                    TriggerFlash(Color.Fuchsia, 8);
                    target.TriggerFlash(Color.Fuchsia, 8);
                }
                else if (distance <= 45)
                {
                    // Trick attack: damage + life siphon
                    LastAction = $"Siphon attack {target.Name}";
                    int damage = AttackPower;
                    bool isCrit = Rand.NextDouble() < CritChance;
                    if (isCrit)
                    {
                        damage = (int)(damage * 1.5f);
                    }

                    combatLog.Add($"{Name} strikes {target.Name} with an Illusionary Blade!");
                    
                    // Take target HP before damaging (to see if they are alive)
                    int targetHealthBefore = target.Hp;
                    target.TakeDamage(damage, Name, combatLog);
                    int actualDamageDealt = targetHealthBefore - target.Hp;

                    if (actualDamageDealt > 0)
                    {
                        // Siphon 40% of damage dealt as healing
                        int healAmount = (int)(actualDamageDealt * 0.4f);
                        Hp = Math.Min(MaxHp, Hp + healAmount);
                        combatLog.Add($"{Name} siphoned {healAmount} HP from the strike! (HP: {Hp}/{MaxHp})");
                        TriggerFlash(Color.LimeGreen, 5);
                    }
                }
                else
                {
                    // Move closer
                    TargetPosition = target.Position;
                    MoveTowardsTarget(0.016f);
                    LastAction = $"Distracting {target.Name}";
                }
            }
            else
            {
                LastAction = "Standing Idle";
            }
        }

        public override void Draw(Graphics g)
        {
            // Draw Decoy if active
            if (HasDecoy)
            {
                // Draw a semi-transparent replica slightly offset
                using (Brush decoyBrush = new SolidBrush(Color.FromArgb(90, 255, 105, 180)))
                {
                    g.FillEllipse(decoyBrush, Position.X - 26, Position.Y - 10, 24, 24);
                    g.DrawEllipse(Pens.Magenta, Position.X - 26, Position.Y - 10, 24, 24);
                }
            }

            // Draw a holographic neon ring around Trickster
            using (Pen pen = new Pen(Color.FromArgb(160, 255, 20, 147), 1.5f))
            {
                pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                g.DrawEllipse(pen, Position.X - 22, Position.Y - 22, 44, 44);
            }

            base.Draw(g);
        }
    }
}
