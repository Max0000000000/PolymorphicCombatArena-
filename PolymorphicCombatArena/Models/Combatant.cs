using System;
using System.Collections.Generic;
using System.Drawing;

namespace PolymorphicCombatArena.Models
{
    public abstract class Combatant
    {
        public string Name { get; set; }
        public int Hp { get; set; }
        public int MaxHp { get; set; }
        public int AttackPower { get; set; }
        public int Defense { get; set; }
        public float Speed { get; set; }
        public PointF Position { get; set; }
        public PointF TargetPosition { get; set; }
        public Combatant? CurrentTarget { get; set; }
        public Color ThemeColor { get; set; }
        public string ClassName => GetType().Name;

        public bool IsDead => Hp <= 0;
        public string LastAction { get; set; } = "Spawned";

        // Statistics
        public int Kills { get; set; }
        public int DamageDealt { get; set; }
        public int DamageTaken { get; set; }
        public int AttacksEvaded { get; set; }
        public int AttacksBlocked { get; set; }
        
        // Status Effects
        public int StunTicks { get; set; }
        public int BurnTicks { get; set; }
        public int ChillTicks { get; set; }
        public int PoisonTicks { get; set; }

        public bool IsStunned => StunTicks > 0;
        public bool IsBurning => BurnTicks > 0;
        public bool IsChilled => ChillTicks > 0;
        public bool IsPoisoned => PoisonTicks > 0;
        
        // Render helper fields
        public bool IsFlashing { get; protected set; }
        private int _flashTicksRemaining = 0;
        private Color _flashColor = Color.White;

        protected Random Rand = new Random();

        protected Combatant(string name, int maxHp, int attackPower, int defense, float speed, PointF position, Color themeColor)
        {
            Name = name;
            MaxHp = maxHp;
            Hp = maxHp;
            AttackPower = attackPower;
            Defense = defense;
            Speed = speed;
            Position = position;
            TargetPosition = position;
            ThemeColor = themeColor;
        }

        // --- Polymorphic Methods ---

        /// <summary>
        /// Executes the action of the combatant for the current simulation frame.
        /// Overridden by subclasses to define unique combat and movement behavior.
        /// </summary>
        public abstract void ExecuteAction(List<Combatant> activeCombatants, List<string> combatLog);

        /// <summary>
        /// Handles taking damage. Can be overridden by subclasses to implement unique mitigation (e.g. Knight shield blocks, Rogue evades).
        /// </summary>
        public virtual void TakeDamage(int damage, string source, List<string> combatLog)
        {
            int actualDamage = Math.Max(1, damage - Defense);
            Hp = Math.Max(0, Hp - actualDamage);
            DamageTaken += actualDamage;
            
            TriggerFlash(Color.Red, 8);
            combatLog.Add($"{Name} ({ClassName}) took {actualDamage} damage from {source}. (HP: {Hp}/{MaxHp})");
        }

        /// <summary>
        /// Renders the combatant visually. Can be overridden by subclasses to draw specific characteristics (shields, spells, weapons).
        /// </summary>
        public virtual void Draw(Graphics g)
        {
            Color renderColor = IsFlashing ? _flashColor : ThemeColor;
            
            // Draw combatant body (circle representation)
            using (Brush brush = new SolidBrush(renderColor))
            {
                g.FillEllipse(brush, Position.X - 16, Position.Y - 16, 32, 32);
            }

            // Draw border
            using (Pen pen = new Pen(Color.FromArgb(200, 20, 20, 20), 2))
            {
                g.DrawEllipse(pen, Position.X - 16, Position.Y - 16, 32, 32);
            }

            // Draw text tag
            using (Font font = new Font("Segoe UI", 9, FontStyle.Bold))
            using (Brush textBrush = new SolidBrush(Color.White))
            {
                string text = $"{Name} [{ClassName.Substring(0, Math.Min(3, ClassName.Length))}]";
                SizeF textSize = g.MeasureString(text, font);
                g.DrawString(text, font, textBrush, Position.X - textSize.Width / 2, Position.Y - 32);
            }

            // Update flash logic
            if (IsFlashing)
            {
                _flashTicksRemaining--;
                if (_flashTicksRemaining <= 0)
                {
                    IsFlashing = false;
                }
            }
        }

        // --- Helper Methods ---

        public void TriggerFlash(Color color, int ticks)
        {
            IsFlashing = true;
            _flashColor = color;
            _flashTicksRemaining = ticks;
        }

        public void MoveTowardsTarget(float deltaTime)
        {
            if (IsStunned) return; // Cannot move if stunned

            float dx = TargetPosition.X - Position.X;
            float dy = TargetPosition.Y - Position.Y;
            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

            if (distance > 2)
            {
                float currentSpeed = Speed;
                if (IsChilled) currentSpeed *= 0.5f; // Chilled status reduces speed by 50%
                if (IsPoisoned) currentSpeed *= 0.8f; // Poison status reduces speed by 20%

                float step = currentSpeed * deltaTime * 60; // scale based on speed
                if (step >= distance)
                {
                    Position = TargetPosition;
                }
                else
                {
                    Position = new PointF(Position.X + (dx / distance) * step, Position.Y + (dy / distance) * step);
                }
            }
        }

        public float DistanceTo(Combatant other)
        {
            float dx = other.Position.X - Position.X;
            float dy = other.Position.Y - Position.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        protected Combatant? FindClosestEnemy(List<Combatant> combatants)
        {
            Combatant? closest = null;
            float minDistance = float.MaxValue;

            foreach (var combatant in combatants)
            {
                if (combatant == this || combatant.IsDead) continue;

                float dist = DistanceTo(combatant);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closest = combatant;
                }
            }

            return closest;
        }
    }
}
