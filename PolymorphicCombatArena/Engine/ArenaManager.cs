using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using PolymorphicCombatArena.Models;

namespace PolymorphicCombatArena.Engine
{
    public class Projectile
    {
        public PointF Start { get; set; }
        public PointF End { get; set; }
        public PointF Current { get; set; }
        public float T { get; set; } = 0f; // 0.0 to 1.0 progress
        public Color Color { get; set; }
        public int Size { get; set; } = 6;
        public float Speed { get; set; } = 0.08f; // Progress step per frame
    }

    public class FloatingText
    {
        public string Text { get; set; } = "";
        public PointF Position { get; set; }
        public Color Color { get; set; } = Color.White;
        public int MaxLife { get; set; } = 45; // updates/frames
        public int Life { get; set; } = 45;
        public float VelocityY { get; set; } = -1.2f;
    }

    public class ArenaManager
    {
        public List<Combatant> Combatants { get; private set; } = new List<Combatant>();
        public List<Projectile> Projectiles { get; private set; } = new List<Projectile>();
        public List<FloatingText> FloatingTexts { get; private set; } = new List<FloatingText>();
        public List<string> CombatLog { get; private set; } = new List<string>();

        private int _tickCount = 0;
        public Size ArenaSize { get; set; } = new Size(600, 400);

        public event Action? ArenaUpdated;

        public void AddCombatant(Combatant combatant)
        {
            Combatants.Add(combatant);
            CombatLog.Add($"[SPAWN] {combatant.Name} the {combatant.ClassName} entered the arena.");
            AddFloatingText("SPAWN!", combatant.Position, Color.LimeGreen);
        }

        public void Clear()
        {
            Combatants.Clear();
            Projectiles.Clear();
            FloatingTexts.Clear();
            CombatLog.Clear();
            CombatLog.Add("[ARENA] Simulation cleared.");
            _tickCount = 0;
            ArenaUpdated?.Invoke();
        }

        public void UpdateSimulation()
        {
            _tickCount++;

            // 1. Update Projectiles
            for (int i = Projectiles.Count - 1; i >= 0; i--)
            {
                var proj = Projectiles[i];
                proj.T += proj.Speed;
                if (proj.T >= 1.0f)
                {
                    Projectiles.RemoveAt(i);
                }
                else
                {
                    // Linear interpolation
                    proj.Current = new PointF(
                        proj.Start.X + (proj.End.X - proj.Start.X) * proj.T,
                        proj.Start.Y + (proj.End.Y - proj.Start.Y) * proj.T
                    );
                }
            }

            // 2. Update Floating Texts
            for (int i = FloatingTexts.Count - 1; i >= 0; i--)
            {
                var ft = FloatingTexts[i];
                ft.Life--;
                if (ft.Life <= 0)
                {
                    FloatingTexts.RemoveAt(i);
                }
                else
                {
                    // Float upwards
                    ft.Position = new PointF(ft.Position.X, ft.Position.Y + ft.VelocityY);
                }
            }

            // 3. Process Status Effects Ticks and Actions
            List<Combatant> aliveCombatants = Combatants.Where(c => !c.IsDead).ToList();
            
            foreach (var combatant in aliveCombatants)
            {
                // Check status ticks
                ProcessStatusTicks(combatant);

                if (combatant.IsDead)
                {
                    HandleDeath(combatant);
                    continue;
                }

                // If not stunned, execute action
                if (!combatant.IsStunned)
                {
                    // Store old positions/targets to detect triggers
                    PointF oldPos = combatant.Position;
                    Combatant? oldTarget = combatant.CurrentTarget;
                    int oldAttacksBlocked = combatant.AttacksBlocked;
                    int oldAttacksEvaded = combatant.AttacksEvaded;
                    int oldDamageDealt = combatant.DamageDealt;

                    // Execute action (polymorphism in action!)
                    combatant.ExecuteAction(Combatants, CombatLog);

                    // Add visual projectiles based on action classes
                    TriggerActionVisuals(combatant, oldPos, oldTarget);
                }
                else
                {
                    combatant.StunTicks--;
                    if (combatant.StunTicks % 20 == 0) // visual stun indicator
                    {
                        AddFloatingText("STUNNED!", combatant.Position, Color.Gold);
                    }
                }
            }

            // Trigger UI Redraw
            ArenaUpdated?.Invoke();
        }

        private void ProcessStatusTicks(Combatant combatant)
        {
            // Burning status: damage every 40 ticks
            if (combatant.IsBurning)
            {
                combatant.BurnTicks--;
                if (_tickCount % 40 == 0)
                {
                    int burnDamage = 5;
                    combatant.Hp = Math.Max(0, combatant.Hp - burnDamage);
                    combatant.DamageTaken += burnDamage;
                    CombatLog.Add($"{combatant.Name} took {burnDamage} BURN damage! (HP: {combatant.Hp}/{combatant.MaxHp})");
                    AddFloatingText($"{burnDamage} Burn!", combatant.Position, Color.OrangeRed);
                    combatant.TriggerFlash(Color.OrangeRed, 6);
                }
            }

            // Poison status: damage every 30 ticks
            if (combatant.IsPoisoned)
            {
                combatant.PoisonTicks--;
                if (_tickCount % 30 == 0)
                {
                    int poisonDamage = 4;
                    combatant.Hp = Math.Max(0, combatant.Hp - poisonDamage);
                    combatant.DamageTaken += poisonDamage;
                    CombatLog.Add($"{combatant.Name} took {poisonDamage} POISON damage! (HP: {combatant.Hp}/{combatant.MaxHp})");
                    AddFloatingText($"{poisonDamage} Poison!", combatant.Position, Color.Lime);
                    combatant.TriggerFlash(Color.YellowGreen, 6);
                }
            }

            // Chill status: just decrement ticks (movement handles the speed halving)
            if (combatant.IsChilled)
            {
                combatant.ChillTicks--;
                if (combatant.ChillTicks % 50 == 0 && !combatant.IsDead)
                {
                    AddFloatingText("SLOWED", combatant.Position, Color.DeepSkyBlue);
                }
            }
        }

        private void HandleDeath(Combatant combatant)
        {
            CombatLog.Add($"[DEATH] {combatant.Name} the {combatant.ClassName} has been defeated!");
            AddFloatingText("DEFEATED", combatant.Position, Color.Red);
            
            // Credit the killer (whoever was targeting them or did the last blow)
            // For simplicity, we search for combatants targeting this one
            foreach (var other in Combatants.Where(c => !c.IsDead))
            {
                if (other.CurrentTarget == combatant)
                {
                    other.Kills++;
                    other.CurrentTarget = null;
                    CombatLog.Add($"[KILL] {other.Name} has slain {combatant.Name}!");
                    AddFloatingText("KILL!", other.Position, Color.Gold);
                    break;
                }
            }
        }

        private void TriggerActionVisuals(Combatant combatant, PointF oldPos, Combatant? oldTarget)
        {
            Combatant? target = combatant.CurrentTarget;
            if (target == null || target.IsDead) return;

            // Detect if they attacked or threw a projectile
            float distance = combatant.DistanceTo(target);

            // Trigger projectile effects based on subclass
            if (combatant is FireMage && combatant.LastAction.Contains("Pyrokinesis"))
            {
                Projectiles.Add(new Projectile
                {
                    Start = combatant.Position,
                    End = target.Position,
                    Current = combatant.Position,
                    Color = Color.OrangeRed,
                    Size = 12,
                    Speed = 0.05f
                });
            }
            else if (combatant is FireMage && combatant.LastAction.Contains("Firebolt"))
            {
                Projectiles.Add(new Projectile
                {
                    Start = combatant.Position,
                    End = target.Position,
                    Current = combatant.Position,
                    Color = Color.Orange,
                    Size = 7,
                    Speed = 0.08f
                });
            }
            else if (combatant is IceMage && combatant.LastAction.Contains("Frostbite"))
            {
                Projectiles.Add(new Projectile
                {
                    Start = combatant.Position,
                    End = target.Position,
                    Current = combatant.Position,
                    Color = Color.DeepSkyBlue,
                    Size = 10,
                    Speed = 0.06f
                });
            }
            else if (combatant is IceMage && combatant.LastAction.Contains("Frostbolt"))
            {
                Projectiles.Add(new Projectile
                {
                    Start = combatant.Position,
                    End = target.Position,
                    Current = combatant.Position,
                    Color = Color.LightCyan,
                    Size = 6,
                    Speed = 0.09f
                });
            }
            else if (combatant is Mage && combatant.LastAction.Contains("Missile"))
            {
                Projectiles.Add(new Projectile
                {
                    Start = combatant.Position,
                    End = target.Position,
                    Current = combatant.Position,
                    Color = Color.LightSkyBlue,
                    Size = 5,
                    Speed = 0.1f
                });
            }
            
            // Draw floating texts above targets when they block/evade/take damage
            // (Takes place via target's TakeDamage, but we add custom indicators here too)
            // If the action contains "Stab" or "Strike" or "Slash" and they are within range
            if (distance <= 50)
            {
                if (combatant.LastAction.Contains("Reckless Strike"))
                {
                    AddFloatingText("RAGE!", combatant.Position, Color.Crimson);
                    AddFloatingText("HEAVY!", target.Position, Color.DarkRed);
                }
                else if (combatant.LastAction.Contains("Shield Bashed"))
                {
                    AddFloatingText("BASH!", target.Position, Color.SteelBlue);
                }
                else if (combatant.LastAction.Contains("Siphon"))
                {
                    AddFloatingText("SIPHON!", combatant.Position, Color.LimeGreen);
                }
            }
        }

        public void AddFloatingText(string text, PointF position, Color color)
        {
            // Add slight randomness to position to prevent overlap
            Random r = new Random();
            PointF randomizedPos = new PointF(
                position.X + r.Next(-12, 12),
                position.Y - r.Next(15, 25)
            );
            FloatingTexts.Add(new FloatingText
            {
                Text = text,
                Position = randomizedPos,
                Color = color
            });
        }

        public void DrawArena(Graphics g)
        {
            // Draw dead combatants on the ground first (as gray faded relics)
            foreach (var combatant in Combatants.Where(c => c.IsDead))
            {
                using (Brush brush = new SolidBrush(Color.FromArgb(50, 80, 80, 80)))
                {
                    g.FillEllipse(brush, combatant.Position.X - 14, combatant.Position.Y - 14, 28, 28);
                }
                g.DrawEllipse(Pens.DimGray, combatant.Position.X - 14, combatant.Position.Y - 14, 28, 28);
                
                // Draw name tag crossed out
                using (Font font = new Font("Segoe UI", 8, FontStyle.Strikeout))
                using (Brush textBrush = new SolidBrush(Color.FromArgb(120, 150, 150, 150)))
                {
                    string text = $"{combatant.Name} [RIP]";
                    SizeF textSize = g.MeasureString(text, font);
                    g.DrawString(text, font, textBrush, combatant.Position.X - textSize.Width / 2, combatant.Position.Y - 26);
                }
            }

            // Draw active combatant status effects & range indicators if selected
            foreach (var combatant in Combatants.Where(c => !c.IsDead))
            {
                // Draw target link line (faint dashed line to target)
                if (combatant.CurrentTarget != null && !combatant.CurrentTarget.IsDead)
                {
                    using (Pen pen = new Pen(Color.FromArgb(40, combatant.ThemeColor), 1))
                    {
                        pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                        g.DrawLine(pen, combatant.Position, combatant.CurrentTarget.Position);
                    }
                }

                // Call polymorphic Draw (which draws custom shields, auras, or indicators)
                combatant.Draw(g);

                // Draw small HP bar above head
                float hpPct = (float)combatant.Hp / combatant.MaxHp;
                int barWidth = 32;
                int barHeight = 4;
                float barX = combatant.Position.X - barWidth / 2;
                float barY = combatant.Position.Y - 22;

                Color hpColor = Color.FromArgb(0, 230, 118); // Green
                if (hpPct < 0.25f) hpColor = Color.Red;
                else if (hpPct < 0.5f) hpColor = Color.Orange;

                using (Brush hpBrush = new SolidBrush(hpColor))
                {
                    g.FillRectangle(hpBrush, barX, barY, barWidth * hpPct, barHeight);
                }
                g.DrawRectangle(Pens.Black, barX, barY, barWidth, barHeight);

                // Draw active debuff icons above health bar
                int debuffOffset = -6;
                if (combatant.IsBurning)
                {
                    g.FillEllipse(Brushes.OrangeRed, barX + debuffOffset, barY - 6, 6, 6);
                    debuffOffset += 8;
                }
                if (combatant.IsChilled)
                {
                    g.FillEllipse(Brushes.DeepSkyBlue, barX + debuffOffset, barY - 6, 6, 6);
                    debuffOffset += 8;
                }
                if (combatant.IsPoisoned)
                {
                    g.FillEllipse(Brushes.LimeGreen, barX + debuffOffset, barY - 6, 6, 6);
                    debuffOffset += 8;
                }
                if (combatant.IsStunned)
                {
                    g.FillEllipse(Brushes.Gold, barX + debuffOffset, barY - 6, 6, 6);
                }
            }

            // Draw Projectiles
            foreach (var proj in Projectiles)
            {
                using (Brush brush = new SolidBrush(proj.Color))
                {
                    g.FillEllipse(brush, proj.Current.X - proj.Size / 2, proj.Current.Y - proj.Size / 2, proj.Size, proj.Size);
                }
            }

            // Draw Floating Texts
            foreach (var ft in FloatingTexts)
            {
                // Fade out text depending on remaining life
                float alpha = (float)ft.Life / ft.MaxLife;
                int alphaVal = Math.Max(0, Math.Min(255, (int)(alpha * 255)));

                using (Font font = new Font("Impact", 10f, FontStyle.Regular))
                using (Brush brush = new SolidBrush(Color.FromArgb(alphaVal, ft.Color)))
                {
                    g.DrawString(ft.Text, font, brush, ft.Position);
                }
            }
        }
    }
}
