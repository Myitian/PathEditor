namespace PathEditor
{
    partial class MainForm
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
            this.LB_Main = new System.Windows.Forms.ListBox();
            this.TB_Main = new System.Windows.Forms.TextBox();
            this.P_Controls = new System.Windows.Forms.Panel();
            this.RB_User = new System.Windows.Forms.RadioButton();
            this.RB_System = new System.Windows.Forms.RadioButton();
            this.B_Reload = new System.Windows.Forms.Button();
            this.B_New = new System.Windows.Forms.Button();
            this.B_Delete = new System.Windows.Forms.Button();
            this.B_MoveUp = new System.Windows.Forms.Button();
            this.B_MoveDown = new System.Windows.Forms.Button();
            this.B_Confirm = new System.Windows.Forms.Button();
            this.P_Controls.SuspendLayout();
            this.SuspendLayout();
            // 
            // LB_Main
            // 
            this.LB_Main.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.LB_Main.Font = new System.Drawing.Font("宋体", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LB_Main.FormattingEnabled = true;
            this.LB_Main.IntegralHeight = false;
            this.LB_Main.ItemHeight = 23;
            this.LB_Main.Location = new System.Drawing.Point(12, 12);
            this.LB_Main.Name = "LB_Main";
            this.LB_Main.Size = new System.Drawing.Size(586, 386);
            this.LB_Main.TabIndex = 0;
            this.LB_Main.SelectedIndexChanged += new System.EventHandler(this.LB_Main_SelectedIndexChanged);
            // 
            // TB_Main
            // 
            this.TB_Main.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TB_Main.Font = new System.Drawing.Font("宋体", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.TB_Main.Location = new System.Drawing.Point(12, 404);
            this.TB_Main.Name = "TB_Main";
            this.TB_Main.Size = new System.Drawing.Size(586, 34);
            this.TB_Main.TabIndex = 1;
            this.TB_Main.TextChanged += new System.EventHandler(this.TB_Main_TextChanged);
            // 
            // P_Controls
            // 
            this.P_Controls.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.P_Controls.Controls.Add(this.RB_User);
            this.P_Controls.Controls.Add(this.RB_System);
            this.P_Controls.Controls.Add(this.B_Reload);
            this.P_Controls.Controls.Add(this.B_New);
            this.P_Controls.Controls.Add(this.B_Delete);
            this.P_Controls.Controls.Add(this.B_MoveUp);
            this.P_Controls.Controls.Add(this.B_MoveDown);
            this.P_Controls.Controls.Add(this.B_Confirm);
            this.P_Controls.Location = new System.Drawing.Point(604, 12);
            this.P_Controls.Name = "P_Controls";
            this.P_Controls.Size = new System.Drawing.Size(184, 426);
            this.P_Controls.TabIndex = 2;
            // 
            // RB_User
            // 
            this.RB_User.AutoSize = true;
            this.RB_User.Checked = true;
            this.RB_User.Location = new System.Drawing.Point(0, 0);
            this.RB_User.Name = "RB_User";
            this.RB_User.Size = new System.Drawing.Size(132, 25);
            this.RB_User.TabIndex = 3;
            this.RB_User.TabStop = true;
            this.RB_User.Text = "用户 Path";
            this.RB_User.UseVisualStyleBackColor = true;
            // 
            // RB_System
            // 
            this.RB_System.AutoSize = true;
            this.RB_System.Location = new System.Drawing.Point(0, 31);
            this.RB_System.Name = "RB_System";
            this.RB_System.Size = new System.Drawing.Size(132, 25);
            this.RB_System.TabIndex = 4;
            this.RB_System.TabStop = true;
            this.RB_System.Text = "系统 Path";
            this.RB_System.UseVisualStyleBackColor = true;
            // 
            // B_Reload
            // 
            this.B_Reload.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.B_Reload.Location = new System.Drawing.Point(0, 62);
            this.B_Reload.Name = "B_Reload";
            this.B_Reload.Size = new System.Drawing.Size(184, 40);
            this.B_Reload.TabIndex = 5;
            this.B_Reload.Text = "重新加载";
            this.B_Reload.UseVisualStyleBackColor = true;
            this.B_Reload.Click += new System.EventHandler(this.B_Reload_Click);
            // 
            // B_New
            // 
            this.B_New.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.B_New.Location = new System.Drawing.Point(0, 102);
            this.B_New.Name = "B_New";
            this.B_New.Size = new System.Drawing.Size(184, 40);
            this.B_New.TabIndex = 7;
            this.B_New.Text = "新建";
            this.B_New.UseVisualStyleBackColor = true;
            this.B_New.Click += new System.EventHandler(this.B_New_Click);
            // 
            // B_Delete
            // 
            this.B_Delete.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.B_Delete.Location = new System.Drawing.Point(0, 142);
            this.B_Delete.Name = "B_Delete";
            this.B_Delete.Size = new System.Drawing.Size(184, 40);
            this.B_Delete.TabIndex = 8;
            this.B_Delete.Text = "删除";
            this.B_Delete.UseVisualStyleBackColor = true;
            this.B_Delete.Click += new System.EventHandler(this.B_Delete_Click);
            // 
            // B_MoveUp
            // 
            this.B_MoveUp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.B_MoveUp.Location = new System.Drawing.Point(0, 182);
            this.B_MoveUp.Name = "B_MoveUp";
            this.B_MoveUp.Size = new System.Drawing.Size(184, 40);
            this.B_MoveUp.TabIndex = 9;
            this.B_MoveUp.Text = "上移";
            this.B_MoveUp.UseVisualStyleBackColor = true;
            this.B_MoveUp.Click += new System.EventHandler(this.B_MoveUp_Click);
            // 
            // B_MoveDown
            // 
            this.B_MoveDown.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.B_MoveDown.Location = new System.Drawing.Point(0, 222);
            this.B_MoveDown.Name = "B_MoveDown";
            this.B_MoveDown.Size = new System.Drawing.Size(184, 40);
            this.B_MoveDown.TabIndex = 10;
            this.B_MoveDown.Text = "下移";
            this.B_MoveDown.UseVisualStyleBackColor = true;
            this.B_MoveDown.Click += new System.EventHandler(this.B_MoveDown_Click);
            // 
            // B_Confirm
            // 
            this.B_Confirm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.B_Confirm.Location = new System.Drawing.Point(0, 387);
            this.B_Confirm.Name = "B_Confirm";
            this.B_Confirm.Size = new System.Drawing.Size(184, 40);
            this.B_Confirm.TabIndex = 6;
            this.B_Confirm.Text = "保存更改";
            this.B_Confirm.UseVisualStyleBackColor = true;
            this.B_Confirm.Click += new System.EventHandler(this.B_Confirm_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.P_Controls);
            this.Controls.Add(this.TB_Main);
            this.Controls.Add(this.LB_Main);
            this.Name = "MainForm";
            this.Text = "路径环境变量编辑器";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.P_Controls.ResumeLayout(false);
            this.P_Controls.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ListBox LB_Main;
        private TextBox TB_Main;
        private Panel P_Controls;
        private RadioButton RB_User;
        private RadioButton RB_System;
        private Button B_Reload;
        private Button B_New;
        private Button B_Delete;
        private Button B_MoveUp;
        private Button B_MoveDown;
        private Button B_Confirm;
    }
}