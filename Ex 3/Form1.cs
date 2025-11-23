using System.Diagnostics.Eventing.Reader;

namespace Ex_3
{
    public partial class Form1 : Form
    {
        private bool raceLocked = false;
        private int raceIndex = -1;
        private bool classLocked = false;
        private int classIndex = -1;
        private int availablePoints = 20;
        private int initialPointsStrength = 10;
        private int initialPointsDexterity = 10;
        private int initialPointsConstitution = 10;
        private int initialPointsIntelligence = 10;
        private int initialPointsWisdom = 10;
        private int initialPointsCharisma = 10;
        private int selectedLevel = 1;
        private int hitPoints = 0;
        private int constitutionFinalValue = 0;


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbClass.Enabled = false;
        }

        private void cmbRace_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (raceLocked)
            {
                cmbRace.SelectedIndex = raceIndex;
                return;
            }
            DialogResult result = MessageBox.Show(
            "Are you sure you want to select this option? This cannot be changed!",
            "Confirm Selection",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                raceLocked = true;
                raceIndex = cmbRace.SelectedIndex;
                cmbRace.Enabled = false;
                cmbClass.Enabled = true;
                switch (raceIndex)
                {
                    case 0:
                        break;

                    case 1:
                        lblDexterityTotal.Text = "+2";
                        lblDexterityTotal.ForeColor = Color.Green;
                        lblConstitutionTotal.Text = "-2";
                        lblConstitutionTotal.ForeColor = Color.Red;
                        break;

                    case 2:
                        lblConstitutionTotal.Text = "+2";
                        lblConstitutionTotal.ForeColor = Color.Green;
                        lblCharismaTotal.Text = "-2";
                        lblCharismaTotal.ForeColor = Color.Red;
                        break;

                    case 3:
                        lblStrengthTotal.Text = "-2";
                        lblStrengthTotal.ForeColor = Color.Red;
                        lblDexterityTotal.Text = "+2";
                        lblDexterityTotal.ForeColor = Color.Green;
                        break;
                }
            }
            else
            {
                cmbRace.SelectedIndex = raceIndex;
            }
        }

        private void cmbClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (classLocked)
            {
                cmbClass.SelectedIndex = classIndex;
                return;
            }
            DialogResult result = MessageBox.Show(
            "Are you sure you want to select this option? This cannot be changed!",
            "Confirm Selection",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                classLocked = true;
                classIndex = cmbClass.SelectedIndex;
                cmbClass.Enabled = false;
                nmStrength.Enabled = true;
                nmDexterity.Enabled = true;
                nmConstitution.Enabled = true;
                nmIntelligence.Enabled = true;
                nmWisdom.Enabled = true;
                nmCharisma.Enabled = true;

            }
            else
            {
                cmbClass.SelectedIndex = classIndex;
            }
        }


        private void nmStrength_ValueChanged(object sender, EventArgs e)
        {
            if (nmStrength.Value > initialPointsStrength)
            {
                if (nmStrength.Value < 14 && availablePoints >= 1)
                {
                    availablePoints = availablePoints - 1;

                    initialPointsStrength += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmStrength.Value < 16 && availablePoints >= 2)
                {
                    availablePoints = availablePoints - 2;

                    initialPointsStrength += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmStrength.Value < 18 && availablePoints >= 3)
                {
                    availablePoints = availablePoints - 3;

                    initialPointsStrength += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmStrength.Value < 20 && availablePoints >= 4)
                {
                    availablePoints = availablePoints - 4;

                    initialPointsStrength += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else
                {
                    MessageBox.Show("Not enough points available!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    nmStrength.Value = initialPointsStrength;
                    return;

                }


            }
            else if (nmStrength.Value < initialPointsStrength)
            {
                if (initialPointsStrength < 14)
                {
                    availablePoints = availablePoints + 1;

                    initialPointsStrength -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsStrength < 16)
                {
                    availablePoints = availablePoints + 2;

                    initialPointsStrength -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsStrength < 18)
                {
                    availablePoints = availablePoints + 3;

                    initialPointsStrength -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsStrength < 20)
                {
                    availablePoints = availablePoints + 4;

                    initialPointsStrength -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else
                {
                    return;
                }
            }
            CheckLabels();
        }

        private void nmDexterity_ValueChanged(object sender, EventArgs e)
        {
            if (nmDexterity.Value > initialPointsDexterity)
            {
                if (nmDexterity.Value < 14 && availablePoints >= 1)
                {
                    availablePoints = availablePoints - 1;

                    initialPointsDexterity += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmDexterity.Value < 16 && availablePoints >= 2)
                {
                    availablePoints = availablePoints - 2;

                    initialPointsDexterity += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmDexterity.Value < 18 && availablePoints >= 3)
                {
                    availablePoints = availablePoints - 3;

                    initialPointsDexterity += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmDexterity.Value < 20 && availablePoints >= 4)
                {
                    availablePoints = availablePoints - 4;

                    initialPointsDexterity += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else
                {
                    MessageBox.Show("Not enough points available!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    nmDexterity.Value = initialPointsDexterity;
                    return;

                }

            }
            else if (nmDexterity.Value < initialPointsDexterity)
            {
                if (initialPointsDexterity < 14)
                {
                    availablePoints = availablePoints + 1;

                    initialPointsDexterity -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsDexterity < 16)
                {
                    availablePoints = availablePoints + 2;

                    initialPointsDexterity -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsDexterity < 18)
                {
                    availablePoints = availablePoints + 3;

                    initialPointsDexterity -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsDexterity < 20)
                {
                    availablePoints = availablePoints + 4;

                    initialPointsDexterity -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else
                {
                    return;
                }
            }
            CheckLabels();
        }

        private void nmConstitution_ValueChanged(object sender, EventArgs e)
        {
            if (nmConstitution.Value > initialPointsConstitution)
            {
                if (nmConstitution.Value < 14 && availablePoints >= 1)
                {
                    availablePoints = availablePoints - 1;

                    initialPointsConstitution += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmConstitution.Value < 16 && availablePoints >= 2)
                {
                    availablePoints = availablePoints - 2;

                    initialPointsConstitution += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmConstitution.Value < 18 && availablePoints >= 3)
                {
                    availablePoints = availablePoints - 3;

                    initialPointsConstitution += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmConstitution.Value < 20 && availablePoints >= 4)
                {
                    availablePoints = availablePoints - 4;

                    initialPointsConstitution += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else
                {
                    MessageBox.Show("Not enough points available!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    nmConstitution.Value = initialPointsConstitution;
                    return;

                }

            }
            else if (nmConstitution.Value < initialPointsConstitution)
            {
                if (initialPointsConstitution < 14)
                {
                    availablePoints = availablePoints + 1;

                    initialPointsConstitution -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsConstitution < 16)
                {
                    availablePoints = availablePoints + 2;

                    initialPointsConstitution -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsConstitution < 18)
                {
                    availablePoints = availablePoints + 3;

                    initialPointsConstitution -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsConstitution < 20)
                {
                    availablePoints = availablePoints + 4;

                    initialPointsConstitution -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else
                {
                    return;
                }
            }
            CheckLabels();
        }

        private void nmIntelligence_ValueChanged(object sender, EventArgs e)
        {
            if (nmIntelligence.Value > initialPointsIntelligence)
            {
                if (nmIntelligence.Value < 14 && availablePoints >= 1)
                {
                    availablePoints = availablePoints - 1;

                    initialPointsIntelligence += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmIntelligence.Value < 16 && availablePoints >= 2)
                {
                    availablePoints = availablePoints - 2;

                    initialPointsIntelligence += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmIntelligence.Value < 18 && availablePoints >= 3)
                {
                    availablePoints = availablePoints - 3;

                    initialPointsIntelligence += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmIntelligence.Value < 20 && availablePoints >= 4)
                {
                    availablePoints = availablePoints - 4;

                    initialPointsIntelligence += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else
                {
                    MessageBox.Show("Not enough points available!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    nmIntelligence.Value = initialPointsIntelligence;
                    return;

                }

            }
            else if (nmIntelligence.Value < initialPointsIntelligence)
            {
                if (initialPointsIntelligence < 14)
                {
                    availablePoints = availablePoints + 1;

                    initialPointsIntelligence -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsIntelligence < 16)
                {
                    availablePoints = availablePoints + 2;

                    initialPointsIntelligence -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsIntelligence < 18)
                {
                    availablePoints = availablePoints + 3;

                    initialPointsIntelligence -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsIntelligence < 20)
                {
                    availablePoints = availablePoints + 4;

                    initialPointsIntelligence -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else
                {
                    return;
                }
            }
            CheckLabels();
        }

        private void nmWisdom_ValueChanged(object sender, EventArgs e)
        {
            if (nmWisdom.Value > initialPointsWisdom)
            {
                if (nmWisdom.Value < 14 && availablePoints >= 1)
                {
                    availablePoints = availablePoints - 1;

                    initialPointsWisdom += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmWisdom.Value < 16 && availablePoints >= 2)
                {
                    availablePoints = availablePoints - 2;

                    initialPointsWisdom += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmWisdom.Value < 18 && availablePoints >= 3)
                {
                    availablePoints = availablePoints - 3;

                    initialPointsWisdom += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmWisdom.Value < 20 && availablePoints >= 4)
                {
                    availablePoints = availablePoints - 4;

                    initialPointsWisdom += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else
                {
                    MessageBox.Show("Not enough points available!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    nmWisdom.Value = initialPointsWisdom;
                    return;

                }

            }
            else if (nmWisdom.Value < initialPointsWisdom)
            {
                if (initialPointsWisdom < 14)
                {
                    availablePoints = availablePoints + 1;
                    initialPointsWisdom -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsWisdom < 16)
                {
                    availablePoints = availablePoints + 2;
                    initialPointsWisdom -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsWisdom < 18)
                {
                    availablePoints = availablePoints + 3;
                    initialPointsWisdom -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsWisdom < 20)
                {
                    availablePoints = availablePoints + 4;
                    initialPointsWisdom -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else
                {
                    return;
                }
            }
            CheckLabels();
        }

        private void nmCharisma_ValueChanged(object sender, EventArgs e)
        {
            if (nmCharisma.Value > initialPointsCharisma)
            {
                if (nmCharisma.Value < 14 && availablePoints >= 1)
                {
                    availablePoints = availablePoints - 1;
                    initialPointsCharisma += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmCharisma.Value < 16 && availablePoints >= 2)
                {
                    availablePoints = availablePoints - 2;
                    initialPointsCharisma += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmCharisma.Value < 18 && availablePoints >= 3)
                {
                    availablePoints = availablePoints - 3;
                    initialPointsCharisma += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (nmCharisma.Value < 20 && availablePoints >= 4)
                {
                    availablePoints = availablePoints - 4;
                    initialPointsCharisma += 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else
                {
                    MessageBox.Show("Not enough points available!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    nmCharisma.Value = initialPointsCharisma;
                    return;

                }

            }
            else if (nmCharisma.Value < initialPointsCharisma)
            {
                if (initialPointsCharisma < 14)
                {
                    availablePoints = availablePoints + 1;
                    initialPointsCharisma -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsCharisma < 16)
                {
                    availablePoints = availablePoints + 2;
                    initialPointsCharisma -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsCharisma < 18)
                {
                    availablePoints = availablePoints + 3;
                    initialPointsCharisma -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else if (initialPointsCharisma < 20)
                {
                    availablePoints = availablePoints + 4;
                    initialPointsCharisma -= 1;
                    lblAttPool.Text = availablePoints.ToString();
                }
                else
                {
                    return;
                }
            }
            CheckLabels();

        }

        private void CheckLabels()
        {
            if (availablePoints == 0)
            {
                btnSetAttributes.Enabled = true;
                btnSetAttributes.BackColor = Color.LightGreen;
            }
            else
            {
                btnSetAttributes.Enabled = false;
                btnSetAttributes.BackColor = SystemColors.Control;
            }
        }

        private void btnSetAttributes_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Are you sure you want to set the attributes? You will not be able to revert the changes",
            "Confirm",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                switch (raceIndex)
                {
                    case 0:
                        lblStrengthTotal.Text = nmStrength.Value.ToString();
                        lblDexterityTotal.Text = nmDexterity.Value.ToString();
                        lblConstitutionTotal.Text = nmConstitution.Value.ToString();
                        lblIntelligenceTotal.Text = nmIntelligence.Value.ToString();
                        lblWisdomTotal.Text = nmWisdom.Value.ToString();
                        lblCharismaTotal.Text = nmCharisma.Value.ToString();
                        break;
                    case 1:
                        lblStrengthTotal.Text = nmStrength.Value.ToString();
                        lblDexterityTotal.Text = (nmDexterity.Value + 2).ToString();
                        lblConstitutionTotal.Text = (nmConstitution.Value - 2).ToString();
                        lblIntelligenceTotal.Text = nmIntelligence.Value.ToString();
                        lblWisdomTotal.Text = nmWisdom.Value.ToString();
                        lblCharismaTotal.Text = nmCharisma.Value.ToString();
                        break;
                    case 2:
                        lblStrengthTotal.Text = nmStrength.Value.ToString();
                        lblDexterityTotal.Text = nmDexterity.Value.ToString();
                        lblConstitutionTotal.Text = (nmConstitution.Value + 2).ToString();
                        lblIntelligenceTotal.Text = nmIntelligence.Value.ToString();
                        lblWisdomTotal.Text = nmWisdom.Value.ToString();
                        lblCharismaTotal.Text = (nmCharisma.Value - 2).ToString();
                        break;
                    case 3:
                        lblStrengthTotal.Text = (nmStrength.Value - 2).ToString();
                        lblDexterityTotal.Text = (nmDexterity.Value + 2).ToString();
                        lblConstitutionTotal.Text = nmConstitution.Value.ToString();
                        lblIntelligenceTotal.Text = nmIntelligence.Value.ToString();
                        lblWisdomTotal.Text = nmWisdom.Value.ToString();
                        lblCharismaTotal.Text = nmCharisma.Value.ToString();
                        break;

                }
                nmStrength.Enabled = false;
                nmDexterity.Enabled = false;
                nmConstitution.Enabled = false;
                nmIntelligence.Enabled = false;
                nmWisdom.Enabled = false;
                nmCharisma.Enabled = false;
                btnSetAttributes.Enabled = false;
                rdbLevel1.Enabled = true;
                rdbLevel1.Checked = true;
                rdbLevel2.Enabled = true;
                rdbLevel3.Enabled = true;
                rdbLevel4.Enabled = true;
                btnCalculateHp.Enabled = true;
            }
            else
            {
                return;
            }

        }

        private void btnCalculateHp_Click(object sender, EventArgs e)
        {
            if (rdbLevel2.Checked)
            {
                selectedLevel = 2;
            }
            else if (rdbLevel3.Checked)
            {
                selectedLevel = 3;
            }
            else if (rdbLevel4.Checked)
            {
                selectedLevel = 4;
            }
            else
            {
                selectedLevel = 1;
            }

            switch (classIndex)
            {
                case 0:
                    hitPoints = 4 * selectedLevel;
                    break;
                case 1:
                    hitPoints = 6 * selectedLevel;
                    break;
                case 2:
                    hitPoints = 8 * selectedLevel;
                    break;
                case 3:
                    hitPoints = 10 * selectedLevel;
                    break;
            }

            constitutionFinalValue = int.Parse(lblConstitutionTotal.Text);

            if(constitutionFinalValue>=12 && constitutionFinalValue<=13)
            {
                hitPoints += selectedLevel * 1;
            }
            else if(constitutionFinalValue>=14 && constitutionFinalValue<=15)
            {
                hitPoints += selectedLevel * 2;
            }
            else if(constitutionFinalValue >= 16 && constitutionFinalValue <= 17)
            {
                hitPoints += selectedLevel * 3;
            }else if(constitutionFinalValue >= 18 && constitutionFinalValue <= 19)
            {
                hitPoints += selectedLevel * 4;
            }
            else if(constitutionFinalValue ==20)
                {
                hitPoints += selectedLevel * 5;
            }

            lblFinalHitPoints.Text = hitPoints.ToString();
        }
    }   
}
