
namespace EMR_Win.UI
{
    partial class Registeration_Allergies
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
            this.PanelLeft = new EMR_Win.Controls.GradientPanel();
            this.panelRight = new EMR_Win.Controls.GradientPanel();
            this.panelBottem = new EMR_Win.Controls.GradientPanel();
            this.lblReactions = new System.Windows.Forms.Label();
            this.checkedListBoxReaction = new System.Windows.Forms.CheckedListBox();
            this.tabAllergies = new System.Windows.Forms.TabControl();
            this.tabDrug = new System.Windows.Forms.TabPage();
            this.tabFood = new System.Windows.Forms.TabPage();
            this.tabOther = new System.Windows.Forms.TabPage();
            this.PanelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.tabAllergies.SuspendLayout();
            this.SuspendLayout();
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
            // panelBottem
            // 
            this.panelBottem.Angle = 90F;
            this.panelBottem.Color1 = System.Drawing.Color.White;
            this.panelBottem.Color2 = System.Drawing.Color.White;
            this.panelBottem.Location = new System.Drawing.Point(10, 656);
            this.panelBottem.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelBottem.Name = "panelBottem";
            this.panelBottem.Size = new System.Drawing.Size(1036, 224);
            this.panelBottem.TabIndex = 2;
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
            // checkedListBoxReaction
            // 
            this.checkedListBoxReaction.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkedListBoxReaction.FormattingEnabled = true;
            this.checkedListBoxReaction.Location = new System.Drawing.Point(11, 105);
            this.checkedListBoxReaction.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.checkedListBoxReaction.Name = "checkedListBoxReaction";
            this.checkedListBoxReaction.ScrollAlwaysVisible = true;
            this.checkedListBoxReaction.Size = new System.Drawing.Size(316, 529);
            this.checkedListBoxReaction.TabIndex = 1;
            // 
            // tabAllergies
            // 
            this.tabAllergies.Controls.Add(this.tabDrug);
            this.tabAllergies.Controls.Add(this.tabFood);
            this.tabAllergies.Controls.Add(this.tabOther);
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
            this.tabDrug.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabDrug.Location = new System.Drawing.Point(4, 31);
            this.tabDrug.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabDrug.Name = "tabDrug";
            this.tabDrug.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabDrug.Size = new System.Drawing.Size(677, 591);
            this.tabDrug.TabIndex = 0;
            this.tabDrug.Text = "DRUG";
            this.tabDrug.UseVisualStyleBackColor = true;
            // 
            // tabFood
            // 
            this.tabFood.Location = new System.Drawing.Point(4, 31);
            this.tabFood.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabFood.Name = "tabFood";
            this.tabFood.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tabFood.Size = new System.Drawing.Size(677, 591);
            this.tabFood.TabIndex = 1;
            this.tabFood.Text = "FOOD";
            this.tabFood.UseVisualStyleBackColor = true;
            // 
            // tabOther
            // 
            this.tabOther.Location = new System.Drawing.Point(4, 31);
            this.tabOther.Name = "tabOther";
            this.tabOther.Size = new System.Drawing.Size(677, 591);
            this.tabOther.TabIndex = 2;
            this.tabOther.Text = "OTHER";
            this.tabOther.UseVisualStyleBackColor = true;
            // 
            // Registeration_Allergies
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1057, 774);
            this.Controls.Add(this.panelBottem);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.PanelLeft);
            this.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Registeration_Allergies";
            this.Text = "Registeration_Allergies";
            this.PanelLeft.ResumeLayout(false);
            this.PanelLeft.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.tabAllergies.ResumeLayout(false);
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
    }
}