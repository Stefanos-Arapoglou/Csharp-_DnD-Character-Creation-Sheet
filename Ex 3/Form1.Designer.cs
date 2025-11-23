namespace Ex_3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpRace = new GroupBox();
            cmbRace = new ComboBox();
            grpClass = new GroupBox();
            cmbClass = new ComboBox();
            grpAttributes = new GroupBox();
            btnSetAttributes = new Button();
            lblAttPool = new Label();
            lblAttLeft = new Label();
            lblCharismaTotal = new Label();
            nmCharisma = new NumericUpDown();
            lblCharisma = new Label();
            lblWisdomTotal = new Label();
            nmWisdom = new NumericUpDown();
            lblWisdom = new Label();
            lblIntelligenceTotal = new Label();
            lblConstitutionTotal = new Label();
            nmIntelligence = new NumericUpDown();
            lblIntelligence = new Label();
            nmConstitution = new NumericUpDown();
            lblConstitution = new Label();
            lblDexterityTotal = new Label();
            nmDexterity = new NumericUpDown();
            lblDexterity = new Label();
            lblStrengthTotal = new Label();
            nmStrength = new NumericUpDown();
            lblStrength = new Label();
            grpLevelHp = new GroupBox();
            lblFinalHitPoints = new Label();
            lblHitPoints = new Label();
            btnCalculateHp = new Button();
            rdbLevel4 = new RadioButton();
            rdbLevel3 = new RadioButton();
            rdbLevel2 = new RadioButton();
            lblLevel = new Label();
            rdbLevel1 = new RadioButton();
            grpRace.SuspendLayout();
            grpClass.SuspendLayout();
            grpAttributes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nmCharisma).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nmWisdom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nmIntelligence).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nmConstitution).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nmDexterity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nmStrength).BeginInit();
            grpLevelHp.SuspendLayout();
            SuspendLayout();
            // 
            // grpRace
            // 
            grpRace.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpRace.BackColor = Color.LightCoral;
            grpRace.Controls.Add(cmbRace);
            grpRace.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 161);
            grpRace.Location = new Point(29, 34);
            grpRace.Name = "grpRace";
            grpRace.Size = new Size(327, 80);
            grpRace.TabIndex = 0;
            grpRace.TabStop = false;
            grpRace.Text = "Choose your Race";
            // 
            // cmbRace
            // 
            cmbRace.FormattingEnabled = true;
            cmbRace.Items.AddRange(new object[] { "Human", "Elf", "Dwarf", "Halfling" });
            cmbRace.Location = new Point(23, 30);
            cmbRace.Name = "cmbRace";
            cmbRace.Size = new Size(287, 33);
            cmbRace.TabIndex = 0;
            cmbRace.SelectionChangeCommitted += cmbRace_SelectionChangeCommitted;
            // 
            // grpClass
            // 
            grpClass.BackColor = Color.PaleGreen;
            grpClass.Controls.Add(cmbClass);
            grpClass.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 161);
            grpClass.Location = new Point(382, 34);
            grpClass.Name = "grpClass";
            grpClass.Size = new Size(256, 80);
            grpClass.TabIndex = 1;
            grpClass.TabStop = false;
            grpClass.Text = "Choose your Class";
            // 
            // cmbClass
            // 
            cmbClass.FormattingEnabled = true;
            cmbClass.Items.AddRange(new object[] { "Wizard", "Rogue", "Cleric", "Fighter" });
            cmbClass.Location = new Point(25, 35);
            cmbClass.Name = "cmbClass";
            cmbClass.Size = new Size(206, 33);
            cmbClass.TabIndex = 0;
            cmbClass.SelectionChangeCommitted += cmbClass_SelectionChangeCommitted;
            // 
            // grpAttributes
            // 
            grpAttributes.BackColor = Color.LightSteelBlue;
            grpAttributes.Controls.Add(btnSetAttributes);
            grpAttributes.Controls.Add(lblAttPool);
            grpAttributes.Controls.Add(lblAttLeft);
            grpAttributes.Controls.Add(lblCharismaTotal);
            grpAttributes.Controls.Add(nmCharisma);
            grpAttributes.Controls.Add(lblCharisma);
            grpAttributes.Controls.Add(lblWisdomTotal);
            grpAttributes.Controls.Add(nmWisdom);
            grpAttributes.Controls.Add(lblWisdom);
            grpAttributes.Controls.Add(lblIntelligenceTotal);
            grpAttributes.Controls.Add(lblConstitutionTotal);
            grpAttributes.Controls.Add(nmIntelligence);
            grpAttributes.Controls.Add(lblIntelligence);
            grpAttributes.Controls.Add(nmConstitution);
            grpAttributes.Controls.Add(lblConstitution);
            grpAttributes.Controls.Add(lblDexterityTotal);
            grpAttributes.Controls.Add(nmDexterity);
            grpAttributes.Controls.Add(lblDexterity);
            grpAttributes.Controls.Add(lblStrengthTotal);
            grpAttributes.Controls.Add(nmStrength);
            grpAttributes.Controls.Add(lblStrength);
            grpAttributes.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 161);
            grpAttributes.Location = new Point(35, 136);
            grpAttributes.Name = "grpAttributes";
            grpAttributes.Size = new Size(321, 446);
            grpAttributes.TabIndex = 2;
            grpAttributes.TabStop = false;
            grpAttributes.Text = "Set your Attributes";
            // 
            // btnSetAttributes
            // 
            btnSetAttributes.Enabled = false;
            btnSetAttributes.Location = new Point(132, 393);
            btnSetAttributes.Name = "btnSetAttributes";
            btnSetAttributes.Size = new Size(94, 34);
            btnSetAttributes.TabIndex = 20;
            btnSetAttributes.Text = "Set";
            btnSetAttributes.UseVisualStyleBackColor = true;
            btnSetAttributes.Click += btnSetAttributes_Click;
            // 
            // lblAttPool
            // 
            lblAttPool.AutoSize = true;
            lblAttPool.BackColor = Color.DarkTurquoise;
            lblAttPool.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 161);
            lblAttPool.Location = new Point(210, 344);
            lblAttPool.Name = "lblAttPool";
            lblAttPool.Size = new Size(40, 31);
            lblAttPool.TabIndex = 19;
            lblAttPool.Text = "20";
            // 
            // lblAttLeft
            // 
            lblAttLeft.AutoSize = true;
            lblAttLeft.Location = new Point(17, 350);
            lblAttLeft.Name = "lblAttLeft";
            lblAttLeft.Size = new Size(173, 25);
            lblAttLeft.TabIndex = 18;
            lblAttLeft.Text = "Attribute Points Left:";
            // 
            // lblCharismaTotal
            // 
            lblCharismaTotal.BackColor = Color.Azure;
            lblCharismaTotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 161);
            lblCharismaTotal.Location = new Point(261, 290);
            lblCharismaTotal.Name = "lblCharismaTotal";
            lblCharismaTotal.Size = new Size(43, 31);
            lblCharismaTotal.TabIndex = 17;
            lblCharismaTotal.Text = "--";
            lblCharismaTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // nmCharisma
            // 
            nmCharisma.Enabled = false;
            nmCharisma.Location = new Point(175, 291);
            nmCharisma.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nmCharisma.Name = "nmCharisma";
            nmCharisma.Size = new Size(51, 31);
            nmCharisma.TabIndex = 16;
            nmCharisma.Value = new decimal(new int[] { 10, 0, 0, 0 });
            nmCharisma.ValueChanged += nmCharisma_ValueChanged;
            // 
            // lblCharisma
            // 
            lblCharisma.AutoSize = true;
            lblCharisma.Location = new Point(17, 290);
            lblCharisma.Name = "lblCharisma";
            lblCharisma.Size = new Size(85, 25);
            lblCharisma.TabIndex = 15;
            lblCharisma.Text = "Charisma";
            // 
            // lblWisdomTotal
            // 
            lblWisdomTotal.BackColor = Color.Azure;
            lblWisdomTotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 161);
            lblWisdomTotal.Location = new Point(261, 242);
            lblWisdomTotal.Name = "lblWisdomTotal";
            lblWisdomTotal.Size = new Size(43, 31);
            lblWisdomTotal.TabIndex = 14;
            lblWisdomTotal.Text = "--";
            lblWisdomTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // nmWisdom
            // 
            nmWisdom.Enabled = false;
            nmWisdom.Location = new Point(175, 243);
            nmWisdom.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nmWisdom.Name = "nmWisdom";
            nmWisdom.Size = new Size(51, 31);
            nmWisdom.TabIndex = 13;
            nmWisdom.Value = new decimal(new int[] { 10, 0, 0, 0 });
            nmWisdom.ValueChanged += nmWisdom_ValueChanged;
            // 
            // lblWisdom
            // 
            lblWisdom.AutoSize = true;
            lblWisdom.Location = new Point(17, 242);
            lblWisdom.Name = "lblWisdom";
            lblWisdom.Size = new Size(79, 25);
            lblWisdom.TabIndex = 12;
            lblWisdom.Text = "Wisdom";
            // 
            // lblIntelligenceTotal
            // 
            lblIntelligenceTotal.BackColor = Color.Azure;
            lblIntelligenceTotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 161);
            lblIntelligenceTotal.Location = new Point(261, 196);
            lblIntelligenceTotal.Name = "lblIntelligenceTotal";
            lblIntelligenceTotal.Size = new Size(43, 31);
            lblIntelligenceTotal.TabIndex = 11;
            lblIntelligenceTotal.Text = "--";
            lblIntelligenceTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblConstitutionTotal
            // 
            lblConstitutionTotal.BackColor = Color.Azure;
            lblConstitutionTotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 161);
            lblConstitutionTotal.Location = new Point(261, 150);
            lblConstitutionTotal.Name = "lblConstitutionTotal";
            lblConstitutionTotal.Size = new Size(43, 31);
            lblConstitutionTotal.TabIndex = 8;
            lblConstitutionTotal.Text = "--";
            lblConstitutionTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // nmIntelligence
            // 
            nmIntelligence.Enabled = false;
            nmIntelligence.Location = new Point(175, 197);
            nmIntelligence.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nmIntelligence.Name = "nmIntelligence";
            nmIntelligence.Size = new Size(51, 31);
            nmIntelligence.TabIndex = 10;
            nmIntelligence.Value = new decimal(new int[] { 10, 0, 0, 0 });
            nmIntelligence.ValueChanged += nmIntelligence_ValueChanged;
            // 
            // lblIntelligence
            // 
            lblIntelligence.AutoSize = true;
            lblIntelligence.Location = new Point(17, 196);
            lblIntelligence.Name = "lblIntelligence";
            lblIntelligence.Size = new Size(101, 25);
            lblIntelligence.TabIndex = 9;
            lblIntelligence.Text = "Intelligence";
            // 
            // nmConstitution
            // 
            nmConstitution.Enabled = false;
            nmConstitution.Location = new Point(175, 151);
            nmConstitution.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nmConstitution.Name = "nmConstitution";
            nmConstitution.Size = new Size(51, 31);
            nmConstitution.TabIndex = 7;
            nmConstitution.Value = new decimal(new int[] { 10, 0, 0, 0 });
            nmConstitution.ValueChanged += nmConstitution_ValueChanged;
            // 
            // lblConstitution
            // 
            lblConstitution.AutoSize = true;
            lblConstitution.Location = new Point(17, 150);
            lblConstitution.Name = "lblConstitution";
            lblConstitution.Size = new Size(109, 25);
            lblConstitution.TabIndex = 6;
            lblConstitution.Text = "Constitution";
            // 
            // lblDexterityTotal
            // 
            lblDexterityTotal.BackColor = Color.Azure;
            lblDexterityTotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 161);
            lblDexterityTotal.Location = new Point(261, 102);
            lblDexterityTotal.Name = "lblDexterityTotal";
            lblDexterityTotal.Size = new Size(43, 31);
            lblDexterityTotal.TabIndex = 5;
            lblDexterityTotal.Text = "--";
            lblDexterityTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // nmDexterity
            // 
            nmDexterity.Enabled = false;
            nmDexterity.Location = new Point(175, 103);
            nmDexterity.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nmDexterity.Name = "nmDexterity";
            nmDexterity.Size = new Size(51, 31);
            nmDexterity.TabIndex = 4;
            nmDexterity.Value = new decimal(new int[] { 10, 0, 0, 0 });
            nmDexterity.ValueChanged += nmDexterity_ValueChanged;
            // 
            // lblDexterity
            // 
            lblDexterity.AutoSize = true;
            lblDexterity.Location = new Point(17, 102);
            lblDexterity.Name = "lblDexterity";
            lblDexterity.Size = new Size(82, 25);
            lblDexterity.TabIndex = 3;
            lblDexterity.Text = "Dexterity";
            // 
            // lblStrengthTotal
            // 
            lblStrengthTotal.BackColor = Color.Azure;
            lblStrengthTotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 161);
            lblStrengthTotal.Location = new Point(261, 56);
            lblStrengthTotal.Name = "lblStrengthTotal";
            lblStrengthTotal.Size = new Size(43, 31);
            lblStrengthTotal.TabIndex = 2;
            lblStrengthTotal.Text = "--";
            lblStrengthTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // nmStrength
            // 
            nmStrength.Enabled = false;
            nmStrength.Location = new Point(175, 57);
            nmStrength.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nmStrength.Name = "nmStrength";
            nmStrength.Size = new Size(51, 31);
            nmStrength.TabIndex = 1;
            nmStrength.Value = new decimal(new int[] { 10, 0, 0, 0 });
            nmStrength.ValueChanged += nmStrength_ValueChanged;
            // 
            // lblStrength
            // 
            lblStrength.AutoSize = true;
            lblStrength.Location = new Point(17, 56);
            lblStrength.Name = "lblStrength";
            lblStrength.Size = new Size(79, 25);
            lblStrength.TabIndex = 0;
            lblStrength.Text = "Strength";
            // 
            // grpLevelHp
            // 
            grpLevelHp.BackColor = Color.LemonChiffon;
            grpLevelHp.Controls.Add(lblFinalHitPoints);
            grpLevelHp.Controls.Add(lblHitPoints);
            grpLevelHp.Controls.Add(btnCalculateHp);
            grpLevelHp.Controls.Add(rdbLevel4);
            grpLevelHp.Controls.Add(rdbLevel3);
            grpLevelHp.Controls.Add(rdbLevel2);
            grpLevelHp.Controls.Add(lblLevel);
            grpLevelHp.Controls.Add(rdbLevel1);
            grpLevelHp.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 161);
            grpLevelHp.Location = new Point(388, 136);
            grpLevelHp.Name = "grpLevelHp";
            grpLevelHp.Size = new Size(250, 446);
            grpLevelHp.TabIndex = 3;
            grpLevelHp.TabStop = false;
            grpLevelHp.Text = "Level & HP";
            // 
            // lblFinalHitPoints
            // 
            lblFinalHitPoints.BackColor = Color.FloralWhite;
            lblFinalHitPoints.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 161);
            lblFinalHitPoints.Location = new Point(112, 331);
            lblFinalHitPoints.Name = "lblFinalHitPoints";
            lblFinalHitPoints.Size = new Size(113, 58);
            lblFinalHitPoints.TabIndex = 7;
            lblFinalHitPoints.Text = "00";
            lblFinalHitPoints.TextAlign = ContentAlignment.MiddleCenter;
            lblFinalHitPoints.UseMnemonic = false;
            // 
            // lblHitPoints
            // 
            lblHitPoints.AutoSize = true;
            lblHitPoints.Location = new Point(19, 331);
            lblHitPoints.Name = "lblHitPoints";
            lblHitPoints.Size = new Size(87, 23);
            lblHitPoints.TabIndex = 6;
            lblHitPoints.Text = "Hit Points:";
            // 
            // btnCalculateHp
            // 
            btnCalculateHp.Enabled = false;
            btnCalculateHp.Location = new Point(54, 237);
            btnCalculateHp.Name = "btnCalculateHp";
            btnCalculateHp.Size = new Size(123, 36);
            btnCalculateHp.TabIndex = 5;
            btnCalculateHp.Text = "Calculate HP";
            btnCalculateHp.UseVisualStyleBackColor = true;
            btnCalculateHp.Click += btnCalculateHp_Click;
            // 
            // rdbLevel4
            // 
            rdbLevel4.AutoSize = true;
            rdbLevel4.Enabled = false;
            rdbLevel4.Location = new Point(94, 160);
            rdbLevel4.Name = "rdbLevel4";
            rdbLevel4.Size = new Size(83, 27);
            rdbLevel4.TabIndex = 4;
            rdbLevel4.Text = "Level 4";
            rdbLevel4.UseVisualStyleBackColor = true;
            // 
            // rdbLevel3
            // 
            rdbLevel3.AutoSize = true;
            rdbLevel3.Enabled = false;
            rdbLevel3.Location = new Point(94, 127);
            rdbLevel3.Name = "rdbLevel3";
            rdbLevel3.Size = new Size(83, 27);
            rdbLevel3.TabIndex = 3;
            rdbLevel3.Text = "Level 3";
            rdbLevel3.UseVisualStyleBackColor = true;
            // 
            // rdbLevel2
            // 
            rdbLevel2.AutoSize = true;
            rdbLevel2.Enabled = false;
            rdbLevel2.Location = new Point(94, 94);
            rdbLevel2.Name = "rdbLevel2";
            rdbLevel2.Size = new Size(83, 27);
            rdbLevel2.TabIndex = 2;
            rdbLevel2.Text = "Level 2";
            rdbLevel2.UseVisualStyleBackColor = true;
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(19, 65);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(48, 23);
            lblLevel.TabIndex = 1;
            lblLevel.Text = "Level";
            // 
            // rdbLevel1
            // 
            rdbLevel1.AutoSize = true;
            rdbLevel1.Enabled = false;
            rdbLevel1.Location = new Point(94, 61);
            rdbLevel1.Name = "rdbLevel1";
            rdbLevel1.Size = new Size(83, 27);
            rdbLevel1.TabIndex = 0;
            rdbLevel1.Text = "Level 1";
            rdbLevel1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(701, 672);
            Controls.Add(grpLevelHp);
            Controls.Add(grpAttributes);
            Controls.Add(grpClass);
            Controls.Add(grpRace);
            Name = "Form1";
            Text = "Character Generator";
            Load += Form1_Load;
            grpRace.ResumeLayout(false);
            grpClass.ResumeLayout(false);
            grpAttributes.ResumeLayout(false);
            grpAttributes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nmCharisma).EndInit();
            ((System.ComponentModel.ISupportInitialize)nmWisdom).EndInit();
            ((System.ComponentModel.ISupportInitialize)nmIntelligence).EndInit();
            ((System.ComponentModel.ISupportInitialize)nmConstitution).EndInit();
            ((System.ComponentModel.ISupportInitialize)nmDexterity).EndInit();
            ((System.ComponentModel.ISupportInitialize)nmStrength).EndInit();
            grpLevelHp.ResumeLayout(false);
            grpLevelHp.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpRace;
        private ComboBox cmbRace;
        private GroupBox grpClass;
        private ComboBox cmbClass;
        private GroupBox grpAttributes;
        private Label lblStrength;
        private Label lblDexterityTotal;
        private NumericUpDown nmDexterity;
        private Label lblDexterity;
        private Label lblStrengthTotal;
        private NumericUpDown nmStrength;
        private Label lblCharismaTotal;
        private NumericUpDown nmCharisma;
        private Label lblCharisma;
        private Label lblWisdomTotal;
        private NumericUpDown nmWisdom;
        private Label lblWisdom;
        private Label lblIntelligenceTotal;
        private Label lblConstitutionTotal;
        private NumericUpDown nmIntelligence;
        private Label lblIntelligence;
        private NumericUpDown nmConstitution;
        private Label lblConstitution;
        private Button btnSetAttributes;
        private Label lblAttPool;
        private Label lblAttLeft;
        private GroupBox grpLevelHp;
        private RadioButton rdbLevel2;
        private Label lblLevel;
        private RadioButton rdbLevel1;
        private RadioButton rdbLevel4;
        private RadioButton rdbLevel3;
        private Label lblFinalHitPoints;
        private Label lblHitPoints;
        private Button btnCalculateHp;
    }
}
