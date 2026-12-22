
namespace EMR_Win.UI
{
    partial class Prefix_Selection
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
            this.gPanelTop = new EMR_Win.Controls.GradientPanel();
            this.btnMore = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.gPanelFill = new EMR_Win.Controls.GradientPanel();
            this.lstPrefix = new System.Windows.Forms.ListBox();
            this.gPanelTop.SuspendLayout();
            this.gPanelFill.SuspendLayout();
            this.SuspendLayout();
            // 
            // gPanelTop
            // 
            this.gPanelTop.Angle = 90F;
            this.gPanelTop.Color1 = System.Drawing.Color.White;
            this.gPanelTop.Color2 = System.Drawing.Color.White;
            this.gPanelTop.Controls.Add(this.btnMore);
            this.gPanelTop.Controls.Add(this.label1);
            this.gPanelTop.Controls.Add(this.btnClose);
            this.gPanelTop.Controls.Add(this.btnSelect);
            this.gPanelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanelTop.Location = new System.Drawing.Point(0, 0);
            this.gPanelTop.Name = "gPanelTop";
            this.gPanelTop.Size = new System.Drawing.Size(749, 50);
            this.gPanelTop.TabIndex = 0;
            // 
            // btnMore
            // 
            this.btnMore.Location = new System.Drawing.Point(527, 10);
            this.btnMore.Name = "btnMore";
            this.btnMore.Size = new System.Drawing.Size(75, 34);
            this.btnMore.TabIndex = 3;
            this.btnMore.Text = "&More";
            this.btnMore.UseVisualStyleBackColor = true;
            this.btnMore.Click += new System.EventHandler(this.btnMore_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 26);
            this.label1.TabIndex = 2;
            this.label1.Text = "Select Prefix Here ..";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(632, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 34);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.Location = new System.Drawing.Point(417, 10);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(75, 34);
            this.btnSelect.TabIndex = 0;
            this.btnSelect.Text = "&Select";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // gPanelFill
            // 
            this.gPanelFill.Angle = 90F;
            this.gPanelFill.Color1 = System.Drawing.Color.White;
            this.gPanelFill.Color2 = System.Drawing.Color.White;
            this.gPanelFill.Controls.Add(this.lstPrefix);
            this.gPanelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelFill.Location = new System.Drawing.Point(0, 50);
            this.gPanelFill.Name = "gPanelFill";
            this.gPanelFill.Padding = new System.Windows.Forms.Padding(15);
            this.gPanelFill.Size = new System.Drawing.Size(749, 430);
            this.gPanelFill.TabIndex = 1;
            // 
            // lstPrefix
            // 
            this.lstPrefix.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstPrefix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstPrefix.FormattingEnabled = true;
            this.lstPrefix.ItemHeight = 26;
            this.lstPrefix.Location = new System.Drawing.Point(15, 15);
            this.lstPrefix.Name = "lstPrefix";
            this.lstPrefix.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lstPrefix.Size = new System.Drawing.Size(719, 400);
            this.lstPrefix.TabIndex = 0;
            this.lstPrefix.DoubleClick += new System.EventHandler(this.lstPrefix_DoubleClick);
            // 
            // Prefix_Selection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(749, 480);
            this.Controls.Add(this.gPanelFill);
            this.Controls.Add(this.gPanelTop);
            this.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "Prefix_Selection";
            this.Text = "Prefix Selection";
            this.Load += new System.EventHandler(this.Prefix_Selection_Load);
            this.gPanelTop.ResumeLayout(false);
            this.gPanelTop.PerformLayout();
            this.gPanelFill.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gPanelTop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSelect;
        private Controls.GradientPanel gPanelFill;
        private System.Windows.Forms.ListBox lstPrefix;
        private System.Windows.Forms.Button btnMore;
    }
}