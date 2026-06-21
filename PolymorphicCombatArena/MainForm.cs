using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PolymorphicCombatArena.Engine;
using PolymorphicCombatArena.Models;

namespace PolymorphicCombatArena
{
    public partial class MainForm : Form
    {
        private ArenaManager _arenaManager = new ArenaManager();
        private Random _rand = new Random();
        private int _lastLogCount = 0;

        private readonly string[] _randomNames = {
            "Arthur", "Galahad", "Ragnar", "Korg", "Ignis", "Jaina", 
            "Frost", "Lich", "Valeera", "Shadow", "Loki", "Sylas",
            "Uther", "Grom", "Kaelthas", "Joker", "Akali", "SubZero"
        };

        private readonly string[] _classes = {
            "Knight", "Berserker", "Fire Mage", "Ice Mage", "Assassin", "Trickster"
        };

        private readonly string[] _presets = {
            "Free-For-All Brawl (1 of Each)",
            "Knights vs Fire Mages (Symmetric Clash)",
            "Rogue Ambush (Assassin Strike)"
        };

        public MainForm()
        {
            InitializeComponent();
            _arenaManager.ArenaUpdated += OnArenaUpdated;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Set up Dropdowns
            cbClass.Items.AddRange(_classes);
            cbClass.SelectedIndex = 0;

            cbPresets.Items.AddRange(_presets);
            cbPresets.SelectedIndex = 0;

            // Generate first random name
            GetRandomName();

            // Set up Grid style for modern dark theme
            StyleLeaderboardGrid();

            // Load initial Brawl preset
            LoadPresetBrawl();
            
            // Sync arena boundary
            _arenaManager.ArenaSize = arenaPanel.Size;
        }

        private void GetRandomName()
        {
            tbName.Text = _randomNames[_rand.Next(_randomNames.Length)] + "_" + _rand.Next(10, 99);
        }

        private void StyleLeaderboardGrid()
        {
            dgvStats.BackgroundColor = Color.FromArgb(25, 25, 30);
            dgvStats.ForeColor = Color.White;
            dgvStats.GridColor = Color.FromArgb(45, 45, 50);
            dgvStats.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 35);
            dgvStats.DefaultCellStyle.ForeColor = Color.White;
            dgvStats.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 176, 255);
            dgvStats.DefaultCellStyle.SelectionForeColor = Color.White;
            
            dgvStats.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 20, 25);
            dgvStats.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvStats.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            dgvStats.EnableHeadersVisualStyles = false;
        }

        private void OnArenaUpdated()
        {
            // Request redraw of GDI+ Canvas
            arenaPanel.Invalidate();

            // Update stats grid
            UpdateLeaderboard();

            // Update log box
            UpdateCombatLog();
        }

        private void UpdateLeaderboard()
        {
            var data = _arenaManager.Combatants
                .Select(c => new
                {
                    c.Name,
                    Class = c.ClassName,
                    HP = c.IsDead ? "RIP" : $"{c.Hp}/{c.MaxHp}",
                    c.Kills,
                    Dealt = c.DamageDealt,
                    Taken = c.DamageTaken
                })
                .OrderByDescending(c => c.Kills)
                .ThenByDescending(c => c.Dealt)
                .ToList();

            dgvStats.DataSource = data;
        }

        private void UpdateCombatLog()
        {
            if (_arenaManager.CombatLog.Count == _lastLogCount) return;

            // Retrieve new lines
            var newLines = _arenaManager.CombatLog.Skip(_lastLogCount).ToList();
            _lastLogCount = _arenaManager.CombatLog.Count;

            foreach (var line in newLines)
            {
                Color logColor = Color.LightGray;

                if (line.Contains("[SPAWN]")) logColor = Color.LimeGreen;
                else if (line.Contains("[DEATH]")) logColor = Color.Crimson;
                else if (line.Contains("[KILL]")) logColor = Color.Gold;
                else if (line.Contains("BLOCKED")) logColor = Color.LightSkyBlue;
                else if (line.Contains("DODGED") || line.Contains("EVADED")) logColor = Color.HotPink;
                else if (line.Contains("STUNNING") || line.Contains("STUNNED")) logColor = Color.Gold;
                else if (line.Contains("PYROKINESIS") || line.Contains("burn")) logColor = Color.OrangeRed;
                else if (line.Contains("FROSTBITE") || line.Contains("Frostbolt")) logColor = Color.DeepSkyBlue;
                else if (line.Contains("SHADOW BLINK") || line.Contains("poison")) logColor = Color.MediumPurple;
                else if (line.Contains("SWAP ILLUSION")) logColor = Color.Fuchsia;
                else if (line.Contains("SIPHON")) logColor = Color.LightGreen;

                AppendTextToLog(line + Environment.NewLine, logColor);
            }
        }

        private void AppendTextToLog(string text, Color color)
        {
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = color;
            rtbLog.AppendText(text);
            rtbLog.SelectionColor = rtbLog.ForeColor;
            
            // Auto scroll to bottom
            rtbLog.ScrollToCaret();
        }

        private void simTimer_Tick(object sender, EventArgs e)
        {
            _arenaManager.UpdateSimulation();
            
            // Check if only one class or person is left standing
            var survivors = _arenaManager.Combatants.Where(c => !c.IsDead).ToList();
            if (survivors.Count <= 1 && _arenaManager.Combatants.Count > 1)
            {
                simTimer.Stop();
                btnPlayPause.Text = "RUN";
                btnPlayPause.BorderColor = Color.FromArgb(0, 230, 118);
                
                if (survivors.Count == 1)
                {
                    var winner = survivors[0];
                    string victoryMsg = $"*** SIMULATION OVER: {winner.Name} ({winner.ClassName}) WINS THE BRAWL! ***";
                    AppendTextToLog(victoryMsg + Environment.NewLine, Color.Gold);
                    _arenaManager.AddFloatingText("VICTORY!", winner.Position, Color.Gold);
                }
                else
                {
                    AppendTextToLog("*** SIMULATION OVER: DRAW! All combatants were defeated. ***" + Environment.NewLine, Color.Crimson);
                }
            }
        }

        private void arenaPanel_Paint(object sender, PaintEventArgs e)
        {
            // Enable high quality drawing
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            _arenaManager.DrawArena(e.Graphics);
        }

        private void btnRandomName_Click(object sender, EventArgs e)
        {
            GetRandomName();
        }

        private void cbClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Adjust recommended HP and Attack values depending on class
            string selectedClass = cbClass.SelectedItem?.ToString() ?? "Knight";
            switch (selectedClass)
            {
                case "Knight":
                    numHp.Value = 150;
                    numAttack.Value = 18;
                    break;
                case "Berserker":
                    numHp.Value = 120;
                    numAttack.Value = 22;
                    break;
                case "Fire Mage":
                    numHp.Value = 90;
                    numAttack.Value = 24;
                    break;
                case "Ice Mage":
                    numHp.Value = 100;
                    numAttack.Value = 18;
                    break;
                case "Assassin":
                    numHp.Value = 95;
                    numAttack.Value = 26;
                    break;
                case "Trickster":
                    numHp.Value = 110;
                    numAttack.Value = 16;
                    break;
            }
        }

        private void btnAddCombatant_Click(object sender, EventArgs e)
        {
            string name = tbName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Polymorphic instantiation based on selection
            string selectedClass = cbClass.SelectedItem?.ToString() ?? "Knight";
            PointF spawnPos = GetRandomSpawnPosition();

            // --- POLYMORPHISM DEMONSTRATION ---
            // We construct the object using the base class reference 'Combatant'
            // but the concrete behavior is governed by the actual instantiated subclass.
            Combatant combatant;
            switch (selectedClass)
            {
                case "Knight":
                    combatant = new Knight(name, spawnPos);
                    break;
                case "Berserker":
                    combatant = new Berserker(name, spawnPos);
                    break;
                case "Fire Mage":
                    combatant = new FireMage(name, spawnPos);
                    break;
                case "Ice Mage":
                    combatant = new IceMage(name, spawnPos);
                    break;
                case "Assassin":
                    combatant = new Assassin(name, spawnPos);
                    break;
                case "Trickster":
                    combatant = new Trickster(name, spawnPos);
                    break;
                default:
                    MessageBox.Show("Invalid class selected.");
                    return;
            }

            // Customize stats from controls
            combatant.MaxHp = (int)numHp.Value;
            combatant.Hp = combatant.MaxHp;
            combatant.AttackPower = (int)numAttack.Value;

            _arenaManager.AddCombatant(combatant);
            GetRandomName(); // Refresh textbox for next add
        }

        private PointF GetRandomSpawnPosition()
        {
            int margin = 40;
            int width = Math.Max(100, arenaPanel.Width - margin * 2);
            int height = Math.Max(100, arenaPanel.Height - margin * 2);
            return new PointF(
                _rand.Next(margin, margin + width),
                _rand.Next(margin, margin + height)
            );
        }

        private void btnPlayPause_Click(object sender, EventArgs e)
        {
            if (simTimer.Enabled)
            {
                simTimer.Stop();
                btnPlayPause.Text = "RUN";
                btnPlayPause.BorderColor = Color.FromArgb(0, 230, 118);
            }
            else
            {
                if (_arenaManager.Combatants.Count(c => !c.IsDead) <= 1)
                {
                    MessageBox.Show("Please spawn at least 2 combatants or load a preset scenario.", "Simulation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                simTimer.Start();
                btnPlayPause.Text = "PAUSE";
                btnPlayPause.BorderColor = Color.FromArgb(255, 152, 0);
            }
        }

        private void btnStep_Click(object sender, EventArgs e)
        {
            if (simTimer.Enabled) simTimer.Stop();
            btnPlayPause.Text = "RUN";
            btnPlayPause.BorderColor = Color.FromArgb(0, 230, 118);
            
            _arenaManager.UpdateSimulation();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            simTimer.Stop();
            btnPlayPause.Text = "RUN";
            btnPlayPause.BorderColor = Color.FromArgb(0, 230, 118);

            rtbLog.Clear();
            _lastLogCount = 0;
            _arenaManager.Clear();
        }

        private void tbSpeed_Scroll(object sender, EventArgs e)
        {
            simTimer.Interval = tbSpeed.Value;
            lblSpeed.Text = $"Engine Update Speed (Interval: {simTimer.Interval}ms)";
        }

        private void btnLoadPreset_Click(object sender, EventArgs e)
        {
            simTimer.Stop();
            btnPlayPause.Text = "RUN";
            btnPlayPause.BorderColor = Color.FromArgb(0, 230, 118);

            rtbLog.Clear();
            _lastLogCount = 0;
            _arenaManager.Clear();

            string selectedPreset = cbPresets.SelectedItem?.ToString() ?? "";
            if (selectedPreset.Contains("Free-For-All"))
            {
                LoadPresetBrawl();
            }
            else if (selectedPreset.Contains("Knights vs Fire Mages"))
            {
                LoadPresetKnightsVsFireMages();
            }
            else if (selectedPreset.Contains("Rogue Ambush"))
            {
                LoadPresetRogueAmbush();
            }
        }

        private void LoadPresetBrawl()
        {
            _arenaManager.AddCombatant(new Knight("Arthur", new PointF(100, 100)));
            _arenaManager.AddCombatant(new Berserker("Ragnar", new PointF(arenaPanel.Width - 100, 100)));
            _arenaManager.AddCombatant(new FireMage("Ignis", new PointF(100, arenaPanel.Height - 100)));
            _arenaManager.AddCombatant(new IceMage("Jaina", new PointF(arenaPanel.Width - 100, arenaPanel.Height - 100)));
            _arenaManager.AddCombatant(new Assassin("Valeera", new PointF(arenaPanel.Width / 2, 80)));
            _arenaManager.AddCombatant(new Trickster("Loki", new PointF(arenaPanel.Width / 2, arenaPanel.Height - 80)));
        }

        private void LoadPresetKnightsVsFireMages()
        {
            // Knights on the left
            _arenaManager.AddCombatant(new Knight("Knight_Lancelot", new PointF(80, arenaPanel.Height * 0.25f)));
            _arenaManager.AddCombatant(new Knight("Knight_Galahad", new PointF(80, arenaPanel.Height * 0.50f)));
            _arenaManager.AddCombatant(new Knight("Knight_Bedivere", new PointF(80, arenaPanel.Height * 0.75f)));

            // Fire Mages on the right
            _arenaManager.AddCombatant(new FireMage("Mage_Brand", new PointF(arenaPanel.Width - 80, arenaPanel.Height * 0.25f)));
            _arenaManager.AddCombatant(new FireMage("Mage_Pyromaniac", new PointF(arenaPanel.Width - 80, arenaPanel.Height * 0.50f)));
            _arenaManager.AddCombatant(new FireMage("Mage_Ignition", new PointF(arenaPanel.Width - 80, arenaPanel.Height * 0.75f)));
        }

        private void LoadPresetRogueAmbush()
        {
            // Defensive Knights holding the center
            float centerX = arenaPanel.Width / 2f;
            float centerY = arenaPanel.Height / 2f;
            
            _arenaManager.AddCombatant(new Knight("Sentinel_Alpha", new PointF(centerX - 40, centerY - 40)));
            _arenaManager.AddCombatant(new Knight("Sentinel_Beta", new PointF(centerX + 40, centerY - 40)));
            _arenaManager.AddCombatant(new Knight("Sentinel_Gamma", new PointF(centerX, centerY + 50)));

            // Stealthy Rogues entering from corners
            _arenaManager.AddCombatant(new Assassin("Shadow_Striker", new PointF(60, 60)));
            _arenaManager.AddCombatant(new Assassin("Venom_Stalker", new PointF(arenaPanel.Width - 60, 60)));
            _arenaManager.AddCombatant(new Trickster("Deceiver_Loki", new PointF(60, arenaPanel.Height - 120)));
            _arenaManager.AddCombatant(new Trickster("Illusion_Master", new PointF(arenaPanel.Width - 60, arenaPanel.Height - 120)));
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (arenaPanel != null)
            {
                _arenaManager.ArenaSize = arenaPanel.Size;
            }
        }
    }
}
