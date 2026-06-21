using PolymorphicCombatArena.Controls;

namespace PolymorphicCombatArena
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            
            // Paneles principales
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlCenter = new System.Windows.Forms.Panel();
            this.arenaPanel = new PolymorphicCombatArena.Controls.DoubleBufferedPanel();
            
            // Controles del Panel Izquierdo (Configuración)
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbAddCombatant = new System.Windows.Forms.GroupBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.cbClass = new System.Windows.Forms.ComboBox();
            this.lblName = new System.Windows.Forms.Label();
            this.tbName = new System.Windows.Forms.TextBox();
            this.btnRandomName = new PolymorphicCombatArena.Controls.ModernButton();
            this.btnAddCombatant = new PolymorphicCombatArena.Controls.ModernButton();
            this.lblHp = new System.Windows.Forms.Label();
            this.numHp = new System.Windows.Forms.NumericUpDown();
            this.lblAttack = new System.Windows.Forms.Label();
            this.numAttack = new System.Windows.Forms.NumericUpDown();
            
            this.gbPresets = new System.Windows.Forms.GroupBox();
            this.cbPresets = new System.Windows.Forms.ComboBox();
            this.btnLoadPreset = new PolymorphicCombatArena.Controls.ModernButton();
            
            this.gbSimulation = new System.Windows.Forms.GroupBox();
            this.btnPlayPause = new PolymorphicCombatArena.Controls.ModernButton();
            this.btnStep = new PolymorphicCombatArena.Controls.ModernButton();
            this.btnReset = new PolymorphicCombatArena.Controls.ModernButton();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.tbSpeed = new System.Windows.Forms.TrackBar();

            // Controles del Panel Derecho (Consola y Estadísticas)
            this.lblLeaderboardTitle = new System.Windows.Forms.Label();
            this.dgvStats = new System.Windows.Forms.DataGridView();
            this.lblLogTitle = new System.Windows.Forms.Label();
            this.rtbLog = new System.Windows.Forms.RichTextBox();

            // Timer de la Simulación
            this.simTimer = new System.Windows.Forms.Timer(this.components);

            this.pnlLeft.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlCenter.SuspendLayout();
            this.gbAddCombatant.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAttack)).BeginInit();
            this.gbPresets.SuspendLayout();
            this.gbSimulation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStats)).BeginInit();
            this.SuspendLayout();

            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.pnlLeft.Controls.Add(this.lblTitle);
            this.pnlLeft.Controls.Add(this.gbAddCombatant);
            this.pnlLeft.Controls.Add(this.gbPresets);
            this.pnlLeft.Controls.Add(this.gbSimulation);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(12);
            this.pnlLeft.Size = new System.Drawing.Size(320, 729);
            this.pnlLeft.TabIndex = 0;

            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(176)))), ((int)(((byte)(255)))));
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(296, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "POLYMORPHIC ARENA";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // gbAddCombatant
            // 
            this.gbAddCombatant.Controls.Add(this.lblClass);
            this.gbAddCombatant.Controls.Add(this.cbClass);
            this.gbAddCombatant.Controls.Add(this.lblName);
            this.gbAddCombatant.Controls.Add(this.tbName);
            this.gbAddCombatant.Controls.Add(this.btnRandomName);
            this.gbAddCombatant.Controls.Add(this.lblHp);
            this.gbAddCombatant.Controls.Add(this.numHp);
            this.gbAddCombatant.Controls.Add(this.lblAttack);
            this.gbAddCombatant.Controls.Add(this.numAttack);
            this.gbAddCombatant.Controls.Add(this.btnAddCombatant);
            this.gbAddCombatant.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gbAddCombatant.ForeColor = System.Drawing.Color.LightGray;
            this.gbAddCombatant.Location = new System.Drawing.Point(12, 75);
            this.gbAddCombatant.Name = "gbAddCombatant";
            this.gbAddCombatant.Size = new System.Drawing.Size(296, 260);
            this.gbAddCombatant.TabIndex = 1;
            this.gbAddCombatant.TabStop = false;
            this.gbAddCombatant.Text = "Add Combatant (Polymorphism)";

            // 
            // lblName
            // 
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            this.lblName.Location = new System.Drawing.Point(12, 25);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(100, 18);
            this.lblName.Text = "Name:";
            // 
            // tbName
            // 
            this.tbName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.tbName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbName.ForeColor = System.Drawing.Color.White;
            this.tbName.Location = new System.Drawing.Point(12, 45);
            this.tbName.Size = new System.Drawing.Size(170, 23);
            this.tbName.TabIndex = 1;
            // 
            // btnRandomName
            // 
            this.btnRandomName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.btnRandomName.Location = new System.Drawing.Point(188, 44);
            this.btnRandomName.Name = "btnRandomName";
            this.btnRandomName.Size = new System.Drawing.Size(95, 24);
            this.btnRandomName.Text = "Random";
            this.btnRandomName.Click += new System.EventHandler(this.btnRandomName_Click);

            // 
            // lblClass
            // 
            this.lblClass.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            this.lblClass.Location = new System.Drawing.Point(12, 75);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(100, 18);
            this.lblClass.Text = "Subclass Type:";
            // 
            // cbClass
            // 
            this.cbClass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.cbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbClass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbClass.ForeColor = System.Drawing.Color.White;
            this.cbClass.FormattingEnabled = true;
            this.cbClass.Location = new System.Drawing.Point(12, 95);
            this.cbClass.Size = new System.Drawing.Size(271, 23);
            this.cbClass.TabIndex = 2;
            this.cbClass.SelectedIndexChanged += new System.EventHandler(this.cbClass_SelectedIndexChanged);

            // 
            // lblHp
            // 
            this.lblHp.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            this.lblHp.Location = new System.Drawing.Point(12, 130);
            this.lblHp.Name = "lblHp";
            this.lblHp.Size = new System.Drawing.Size(100, 18);
            this.lblHp.Text = "Base HP:";
            // 
            // numHp
            // 
            this.numHp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.numHp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numHp.ForeColor = System.Drawing.Color.White;
            this.numHp.Location = new System.Drawing.Point(12, 150);
            this.numHp.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numHp.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numHp.Value = new decimal(new int[] { 100, 0, 0, 0 });
            this.numHp.Size = new System.Drawing.Size(120, 23);

            // 
            // lblAttack
            // 
            this.lblAttack.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            this.lblAttack.Location = new System.Drawing.Point(150, 130);
            this.lblAttack.Name = "lblAttack";
            this.lblAttack.Size = new System.Drawing.Size(100, 18);
            this.lblAttack.Text = "Attack Power:";
            // 
            // numAttack
            // 
            this.numAttack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.numAttack.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numAttack.ForeColor = System.Drawing.Color.White;
            this.numAttack.Location = new System.Drawing.Point(150, 150);
            this.numAttack.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numAttack.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numAttack.Value = new decimal(new int[] { 20, 0, 0, 0 });
            this.numAttack.Size = new System.Drawing.Size(133, 23);

            // 
            // btnAddCombatant
            // 
            this.btnAddCombatant.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(230)))), ((int)(((byte)(118)))));
            this.btnAddCombatant.Location = new System.Drawing.Point(12, 195);
            this.btnAddCombatant.Name = "btnAddCombatant";
            this.btnAddCombatant.Size = new System.Drawing.Size(271, 45);
            this.btnAddCombatant.Text = "INSTANTIATE OBJECT";
            this.btnAddCombatant.Click += new System.EventHandler(this.btnAddCombatant_Click);

            // 
            // gbPresets
            // 
            this.gbPresets.Controls.Add(this.cbPresets);
            this.gbPresets.Controls.Add(this.btnLoadPreset);
            this.gbPresets.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gbPresets.ForeColor = System.Drawing.Color.LightGray;
            this.gbPresets.Location = new System.Drawing.Point(12, 345);
            this.gbPresets.Name = "gbPresets";
            this.gbPresets.Size = new System.Drawing.Size(296, 120);
            this.gbPresets.TabIndex = 2;
            this.gbPresets.TabStop = false;
            this.gbPresets.Text = "Arena Faction Presets";

            // 
            // cbPresets
            // 
            this.cbPresets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.cbPresets.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPresets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbPresets.ForeColor = System.Drawing.Color.White;
            this.cbPresets.FormattingEnabled = true;
            this.cbPresets.Location = new System.Drawing.Point(12, 35);
            this.cbPresets.Size = new System.Drawing.Size(271, 23);
            this.cbPresets.TabIndex = 0;

            // 
            // btnLoadPreset
            // 
            this.btnLoadPreset.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(64)))), ((int)(((byte)(129)))));
            this.btnLoadPreset.Location = new System.Drawing.Point(12, 70);
            this.btnLoadPreset.Name = "btnLoadPreset";
            this.btnLoadPreset.Size = new System.Drawing.Size(271, 38);
            this.btnLoadPreset.Text = "LOAD SCENARIO";
            this.btnLoadPreset.Click += new System.EventHandler(this.btnLoadPreset_Click);

            // 
            // gbSimulation
            // 
            this.gbSimulation.Controls.Add(this.btnPlayPause);
            this.gbSimulation.Controls.Add(this.btnStep);
            this.gbSimulation.Controls.Add(this.btnReset);
            this.gbSimulation.Controls.Add(this.lblSpeed);
            this.gbSimulation.Controls.Add(this.tbSpeed);
            this.gbSimulation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gbSimulation.ForeColor = System.Drawing.Color.LightGray;
            this.gbSimulation.Location = new System.Drawing.Point(12, 475);
            this.gbSimulation.Name = "gbSimulation";
            this.gbSimulation.Size = new System.Drawing.Size(296, 220);
            this.gbSimulation.TabIndex = 3;
            this.gbSimulation.TabStop = false;
            this.gbSimulation.Text = "Simulation Sandbox Controls";

            // 
            // btnPlayPause
            // 
            this.btnPlayPause.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(230)))), ((int)(((byte)(118)))));
            this.btnPlayPause.Location = new System.Drawing.Point(12, 30);
            this.btnPlayPause.Name = "btnPlayPause";
            this.btnPlayPause.Size = new System.Drawing.Size(130, 45);
            this.btnPlayPause.Text = "RUN";
            this.btnPlayPause.Click += new System.EventHandler(this.btnPlayPause_Click);

            // 
            // btnStep
            // 
            this.btnStep.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(176)))), ((int)(((byte)(255)))));
            this.btnStep.Location = new System.Drawing.Point(153, 30);
            this.btnStep.Name = "btnStep";
            this.btnStep.Size = new System.Drawing.Size(130, 45);
            this.btnStep.Text = "SINGLE STEP";
            this.btnStep.Click += new System.EventHandler(this.btnStep_Click);

            // 
            // btnReset
            // 
            this.btnReset.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnReset.Location = new System.Drawing.Point(12, 85);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(271, 38);
            this.btnReset.Text = "RESET ENGINE";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            // 
            // lblSpeed
            // 
            this.lblSpeed.Font = new System.Drawing.Font("Segoe UI", 8.5f);
            this.lblSpeed.Location = new System.Drawing.Point(12, 140);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(271, 18);
            this.lblSpeed.Text = "Engine Update Speed (Interval: 16ms)";
            // 
            // tbSpeed
            // 
            this.tbSpeed.Location = new System.Drawing.Point(12, 165);
            this.tbSpeed.Maximum = 150;
            this.tbSpeed.Minimum = 10;
            this.tbSpeed.Value = 16;
            this.tbSpeed.Size = new System.Drawing.Size(271, 45);
            this.tbSpeed.TickStyle = System.Windows.Forms.TickStyle.None;
            this.tbSpeed.Scroll += new System.EventHandler(this.tbSpeed_Scroll);

            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.pnlRight.Controls.Add(this.lblLeaderboardTitle);
            this.pnlRight.Controls.Add(this.dgvStats);
            this.pnlRight.Controls.Add(this.lblLogTitle);
            this.pnlRight.Controls.Add(this.rtbLog);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(904, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(12);
            this.pnlRight.Size = new System.Drawing.Size(360, 729);
            this.pnlRight.TabIndex = 1;

            // 
            // lblLeaderboardTitle
            // 
            this.lblLeaderboardTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLeaderboardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(176)))), ((int)(((byte)(255)))));
            this.lblLeaderboardTitle.Location = new System.Drawing.Point(12, 12);
            this.lblLeaderboardTitle.Name = "lblLeaderboardTitle";
            this.lblLeaderboardTitle.Size = new System.Drawing.Size(336, 25);
            this.lblLeaderboardTitle.Text = "LEADERBOARD & OBJECT STATS";
            this.lblLeaderboardTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // dgvStats
            // 
            this.dgvStats.AllowUserToAddRows = false;
            this.dgvStats.AllowUserToDeleteRows = false;
            this.dgvStats.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStats.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.dgvStats.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStats.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStats.Location = new System.Drawing.Point(12, 45);
            this.dgvStats.Name = "dgvStats";
            this.dgvStats.ReadOnly = true;
            this.dgvStats.RowHeadersVisible = false;
            this.dgvStats.Size = new System.Drawing.Size(336, 250);
            this.dgvStats.TabIndex = 1;

            // 
            // lblLogTitle
            // 
            this.lblLogTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLogTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(176)))), ((int)(((byte)(255)))));
            this.lblLogTitle.Location = new System.Drawing.Point(12, 310);
            this.lblLogTitle.Name = "lblLogTitle";
            this.lblLogTitle.Size = new System.Drawing.Size(336, 25);
            this.lblLogTitle.Text = "REAL-TIME COMBAT LOGGER";
            this.lblLogTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // rtbLog
            // 
            this.rtbLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(25)))));
            this.rtbLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbLog.Font = new System.Drawing.Font("Consolas", 8.5f);
            this.rtbLog.ForeColor = System.Drawing.Color.LightGray;
            this.rtbLog.Location = new System.Drawing.Point(12, 340);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new System.Drawing.Size(336, 377);
            this.rtbLog.TabIndex = 3;
            this.rtbLog.Text = "";

            // 
            // pnlCenter
            // 
            this.pnlCenter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(25)))));
            this.pnlCenter.Controls.Add(this.arenaPanel);
            this.pnlCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCenter.Location = new System.Drawing.Point(320, 0);
            this.pnlCenter.Name = "pnlCenter";
            this.pnlCenter.Padding = new System.Windows.Forms.Padding(16);
            this.pnlCenter.Size = new System.Drawing.Size(584, 729);
            this.pnlCenter.TabIndex = 2;

            // 
            // arenaPanel
            // 
            this.arenaPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(22)))));
            this.arenaPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.arenaPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.arenaPanel.Location = new System.Drawing.Point(16, 16);
            this.arenaPanel.Name = "arenaPanel";
            this.arenaPanel.Size = new System.Drawing.Size(552, 697);
            this.arenaPanel.TabIndex = 0;
            this.arenaPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.arenaPanel_Paint);

            // 
            // simTimer
            // 
            this.simTimer.Interval = 16;
            this.simTimer.Tick += new System.EventHandler(this.simTimer_Tick);

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(1264, 729);
            this.Controls.Add(this.pnlCenter);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.MinimumSize = new System.Drawing.Size(1100, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Polymorphic Combat Arena - OOP Class Constructor & Inheritance Sandbox";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            
            this.pnlLeft.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlCenter.ResumeLayout(false);
            this.gbAddCombatant.ResumeLayout(false);
            this.gbAddCombatant.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAttack)).EndInit();
            this.gbPresets.ResumeLayout(false);
            this.gbSimulation.ResumeLayout(false);
            this.gbSimulation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStats)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlCenter;
        private PolymorphicCombatArena.Controls.DoubleBufferedPanel arenaPanel;
        
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbAddCombatant;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ComboBox cbClass;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox tbName;
        private PolymorphicCombatArena.Controls.ModernButton btnRandomName;
        private PolymorphicCombatArena.Controls.ModernButton btnAddCombatant;
        private System.Windows.Forms.Label lblHp;
        private System.Windows.Forms.NumericUpDown numHp;
        private System.Windows.Forms.Label lblAttack;
        private System.Windows.Forms.NumericUpDown numAttack;
        
        private System.Windows.Forms.GroupBox gbPresets;
        private System.Windows.Forms.ComboBox cbPresets;
        private PolymorphicCombatArena.Controls.ModernButton btnLoadPreset;
        
        private System.Windows.Forms.GroupBox gbSimulation;
        private PolymorphicCombatArena.Controls.ModernButton btnPlayPause;
        private PolymorphicCombatArena.Controls.ModernButton btnStep;
        private PolymorphicCombatArena.Controls.ModernButton btnReset;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.TrackBar tbSpeed;

        private System.Windows.Forms.Label lblLeaderboardTitle;
        private System.Windows.Forms.DataGridView dgvStats;
        private System.Windows.Forms.Label lblLogTitle;
        private System.Windows.Forms.RichTextBox rtbLog;

        private System.Windows.Forms.Timer simTimer;
    }
}
