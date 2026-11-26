
namespace EMR_Win.UI
{
    partial class Registration_Allergies
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelBottem = new EMR_Win.Controls.GradientPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.chkSevere = new System.Windows.Forms.CheckBox();
            this.chkModerate = new System.Windows.Forms.CheckBox();
            this.chkMild = new System.Windows.Forms.CheckBox();
            this.lblRemark = new System.Windows.Forms.Label();
            this.lblSeverity = new System.Windows.Forms.Label();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.panelRight = new EMR_Win.Controls.GradientPanel();
            this.tabAllergies = new System.Windows.Forms.TabControl();
            this.tabDrug = new System.Windows.Forms.TabPage();
            this.checkedListBoxDrug = new System.Windows.Forms.CheckedListBox();
            this.tabFood = new System.Windows.Forms.TabPage();
            this.checkedListBoxFood = new System.Windows.Forms.CheckedListBox();
            this.tabOther = new System.Windows.Forms.TabPage();
            this.checkedListBoxOther = new System.Windows.Forms.CheckedListBox();
            this.PanelLeft = new EMR_Win.Controls.GradientPanel();
            this.checkedListBoxReaction = new System.Windows.Forms.CheckedListBox();
            this.lblReactions = new System.Windows.Forms.Label();
            this.panelBottem.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.tabAllergies.SuspendLayout();
            this.tabDrug.SuspendLayout();
            this.tabFood.SuspendLayout();
            this.tabOther.SuspendLayout();
            this.PanelLeft.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBottem
            // 
            this.panelBottem.Angle = 90F;
            this.panelBottem.Color1 = System.Drawing.Color.White;
            this.panelBottem.Color2 = System.Drawing.Color.White;
            this.panelBottem.Controls.Add(this.btnSave);
            this.panelBottem.Controls.Add(this.txtRemark);
            this.panelBottem.Controls.Add(this.chkSevere);
            this.panelBottem.Controls.Add(this.chkModerate);
            this.panelBottem.Controls.Add(this.chkMild);
            this.panelBottem.Controls.Add(this.lblRemark);
            this.panelBottem.Controls.Add(this.lblSeverity);
            this.panelBottem.Controls.Add(this.txtPatientID);
            this.panelBottem.Location = new System.Drawing.Point(10, 656);
            this.panelBottem.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelBottem.Name = "panelBottem";
            this.panelBottem.Size = new System.Drawing.Size(1036, 224);
            this.panelBottem.TabIndex = 2;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(904, 47);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 40);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtRemark
            // 
            this.txtRemark.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemark.Location = new System.Drawing.Point(413, 47);
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.Size = new System.Drawing.Size(358, 37);
            this.txtRemark.TabIndex = 2;
            // 
            // chkSevere
            // 
            this.chkSevere.AutoSize = true;
            this.chkSevere.BackColor = System.Drawing.Color.Transparent;
            this.chkSevere.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSevere.Location = new System.Drawing.Point(287, 55);
            this.chkSevere.Name = "chkSevere";
            this.chkSevere.Size = new System.Drawing.Size(82, 34);
            this.chkSevere.TabIndex = 1;
            this.chkSevere.Text = "Severe";
            this.chkSevere.UseVisualStyleBackColor = false;
            // 
            // chkModerate
            // 
            this.chkModerate.AutoSize = true;
            this.chkModerate.BackColor = System.Drawing.Color.Transparent;
            this.chkModerate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkModerate.Location = new System.Drawing.Point(149, 55);
            this.chkModerate.Name = "chkModerate";
            this.chkModerate.Size = new System.Drawing.Size(102, 34);
            this.chkModerate.TabIndex = 1;
            this.chkModerate.Text = "Moderate";
            this.chkModerate.UseVisualStyleBackColor = false;
            // 
            // chkMild
            // 
            this.chkMild.AutoSize = true;
            this.chkMild.BackColor = System.Drawing.Color.Transparent;
            this.chkMild.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkMild.Location = new System.Drawing.Point(34, 55);
            this.chkMild.Name = "chkMild";
            this.chkMild.Size = new System.Drawing.Size(64, 34);
            this.chkMild.TabIndex = 1;
            this.chkMild.Text = "Mild";
            this.chkMild.UseVisualStyleBackColor = false;
            // 
            // lblRemark
            // 
            this.lblRemark.AutoSize = true;
            this.lblRemark.BackColor = System.Drawing.Color.Transparent;
            this.lblRemark.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemark.Location = new System.Drawing.Point(408, 16);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(68, 30);
            this.lblRemark.TabIndex = 0;
            this.lblRemark.Text = "Remark";
            // 
            // lblSeverity
            // 
            this.lblSeverity.AutoSize = true;
            this.lblSeverity.BackColor = System.Drawing.Color.Transparent;
            this.lblSeverity.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeverity.Location = new System.Drawing.Point(16, 16);
            this.lblSeverity.Name = "lblSeverity";
            this.lblSeverity.Size = new System.Drawing.Size(70, 30);
            this.lblSeverity.TabIndex = 0;
            this.lblSeverity.Text = "Severity";
            // 
            // txtPatientID
            // 
            this.txtPatientID.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientID.Location = new System.Drawing.Point(927, 49);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(16, 37);
            this.txtPatientID.TabIndex = 4;
            // 
            // panelRight
            // 
            this.panelRight.Angle = 90F;
            this.panelRight.Color1 = System.Drawing.Color.White;
            this.panelRight.Color2 = System.Drawing.Color.White;
            this.panelRight.Controls.Add(this.tabAllergies);
            this.panelRight.Location = new System.Drawing.Point(356, 4);
            this.panelRight.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(690, 643);
            this.panelRight.TabIndex = 1;
            // 
            // tabAllergies
            // 
            this.tabAllergies.Controls.Add(this.tabDrug);
            this.tabAllergies.Controls.Add(this.tabFood);
            this.tabAllergies.Controls.Add(this.tabOther);
            this.tabAllergies.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabAllergies.Location = new System.Drawing.Point(3, 13);
            this.tabAllergies.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabAllergies.Name = "tabAllergies";
            this.tabAllergies.SelectedIndex = 0;
            this.tabAllergies.Size = new System.Drawing.Size(685, 626);
            this.tabAllergies.TabIndex = 0;
            // 
            // tabDrug
            // 
            this.tabDrug.AutoScroll = true;
            this.tabDrug.Controls.Add(this.checkedListBoxDrug);
            this.tabDrug.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabDrug.Location = new System.Drawing.Point(4, 39);
            this.tabDrug.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabDrug.Name = "tabDrug";
            this.tabDrug.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabDrug.Size = new System.Drawing.Size(677, 583);
            this.tabDrug.TabIndex = 0;
            this.tabDrug.Text = "DRUG";
            this.tabDrug.UseVisualStyleBackColor = true;
            // 
            // checkedListBoxDrug
            // 
            this.checkedListBoxDrug.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkedListBoxDrug.FormattingEnabled = true;
            this.checkedListBoxDrug.Location = new System.Drawing.Point(37, 34);
            this.checkedListBoxDrug.Name = "checkedListBoxDrug";
            this.checkedListBoxDrug.Size = new System.Drawing.Size(696, 516);
            this.checkedListBoxDrug.TabIndex = 0;
            // 
            // tabFood
            // 
            this.tabFood.Controls.Add(this.checkedListBoxFood);
            this.tabFood.Location = new System.Drawing.Point(4, 39);
            this.tabFood.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabFood.Name = "tabFood";
            this.tabFood.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabFood.Size = new System.Drawing.Size(677, 583);
            this.tabFood.TabIndex = 1;
            this.tabFood.Text = "FOOD";
            this.tabFood.UseVisualStyleBackColor = true;
            // 
            // checkedListBoxFood
            // 
            this.checkedListBoxFood.FormattingEnabled = true;
            this.checkedListBoxFood.Location = new System.Drawing.Point(37, 34);
            this.checkedListBoxFood.Name = "checkedListBoxFood";
            this.checkedListBoxFood.Size = new System.Drawing.Size(589, 516);
            this.checkedListBoxFood.TabIndex = 0;
            // 
            // tabOther
            // 
            this.tabOther.Controls.Add(this.checkedListBoxOther);
            this.tabOther.Location = new System.Drawing.Point(4, 39);
            this.tabOther.Name = "tabOther";
            this.tabOther.Size = new System.Drawing.Size(677, 583);
            this.tabOther.TabIndex = 2;
            this.tabOther.Text = "OTHER";
            this.tabOther.UseVisualStyleBackColor = true;
            // 
            // checkedListBoxOther
            // 
            this.checkedListBoxOther.FormattingEnabled = true;
            this.checkedListBoxOther.Location = new System.Drawing.Point(37, 34);
            this.checkedListBoxOther.Name = "checkedListBoxOther";
            this.checkedListBoxOther.Size = new System.Drawing.Size(589, 516);
            this.checkedListBoxOther.TabIndex = 0;
            // 
            // PanelLeft
            // 
            this.PanelLeft.Angle = 90F;
            this.PanelLeft.Color1 = System.Drawing.Color.White;
            this.PanelLeft.Color2 = System.Drawing.Color.White;
            this.PanelLeft.Controls.Add(this.checkedListBoxReaction);
            this.PanelLeft.Controls.Add(this.lblReactions);
            this.PanelLeft.Location = new System.Drawing.Point(10, 4);
            this.PanelLeft.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PanelLeft.Name = "PanelLeft";
            this.PanelLeft.Size = new System.Drawing.Size(340, 643);
            this.PanelLeft.TabIndex = 0;
            // 
            // checkedListBoxReaction
            // 
            this.checkedListBoxReaction.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkedListBoxReaction.FormattingEnabled = true;
            this.checkedListBoxReaction.Location = new System.Drawing.Point(21, 86);
            this.checkedListBoxReaction.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.checkedListBoxReaction.Name = "checkedListBoxReaction";
            this.checkedListBoxReaction.ScrollAlwaysVisible = true;
            this.checkedListBoxReaction.Size = new System.Drawing.Size(316, 516);
            this.checkedListBoxReaction.TabIndex = 1;
            // 
            // lblReactions
            // 
            this.lblReactions.AutoSize = true;
            this.lblReactions.BackColor = System.Drawing.Color.Transparent;
            this.lblReactions.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReactions.Location = new System.Drawing.Point(14, 36);
            this.lblReactions.Name = "lblReactions";
            this.lblReactions.Size = new System.Drawing.Size(107, 38);
            this.lblReactions.TabIndex = 0;
            this.lblReactions.Text = "Reactions";
            // 
            // Registration_Allergies
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1057, 774);
            this.Controls.Add(this.panelBottem);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.PanelLeft);
            this.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Registration_Allergies";
            this.Text = "Allergies";
            this.Load += new System.EventHandler(this.Registration_Allergies_Load);
            this.panelBottem.ResumeLayout(false);
            this.panelBottem.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.tabAllergies.ResumeLayout(false);
            this.tabDrug.ResumeLayout(false);
            this.tabFood.ResumeLayout(false);
            this.tabOther.ResumeLayout(false);
            this.PanelLeft.ResumeLayout(false);
            this.PanelLeft.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel PanelLeft;
        private Controls.GradientPanel panelRight;
        private Controls.GradientPanel panelBottem;
        private System.Windows.Forms.Label lblReactions;
        private System.Windows.Forms.CheckedListBox checkedListBoxReaction;
        private System.Windows.Forms.TabControl tabAllergies;
        private System.Windows.Forms.TabPage tabDrug;
        private System.Windows.Forms.TabPage tabFood;
        private System.Windows.Forms.TabPage tabOther;
        private System.Windows.Forms.CheckedListBox checkedListBoxDrug;
        private System.Windows.Forms.CheckedListBox checkedListBoxFood;
        private System.Windows.Forms.CheckedListBox checkedListBoxOther;
        private System.Windows.Forms.CheckBox chkSevere;
        private System.Windows.Forms.CheckBox chkModerate;
        private System.Windows.Forms.CheckBox chkMild;
        private System.Windows.Forms.Label lblSeverity;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.Label lblRemark;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtPatientID;
    }
}