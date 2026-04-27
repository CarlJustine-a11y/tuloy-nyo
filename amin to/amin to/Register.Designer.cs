namespace amin_to
{
    partial class Register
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
            panel2 = new Panel();
            label2 = new Label();
            label3 = new Label();
            btnSignin = new Button();
            btnSignup = new Button();
            txtPass = new TextBox();
            txtUser = new TextBox();
            label5 = new Label();
            label4 = new Label();
            txtConfirm = new TextBox();
            label1 = new Label();
            chkShow = new CheckBox();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(64, 0, 0);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(btnSignin);
            panel2.ForeColor = Color.Gray;
            panel2.Location = new Point(-5, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(297, 398);
            panel2.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(3, 30);
            label2.Name = "label2";
            label2.Size = new Size(291, 25);
            label2.TabIndex = 1;
            label2.Text = "HOTEL MANAGEMENT SYSTEM";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(27, 304);
            label3.Name = "label3";
            label3.Size = new Size(236, 25);
            label3.TabIndex = 7;
            label3.Text = "SIGN IN YOUR ACCOUNT";
            label3.Click += label3_Click;
            // 
            // btnSignin
            // 
            btnSignin.Location = new Point(27, 342);
            btnSignin.Name = "btnSignin";
            btnSignin.Size = new Size(246, 42);
            btnSignin.TabIndex = 0;
            btnSignin.Text = "SIGN IN";
            btnSignin.UseVisualStyleBackColor = true;
            btnSignin.Click += btnSignin_Click;
            // 
            // btnSignup
            // 
            btnSignup.Location = new Point(311, 259);
            btnSignup.Name = "btnSignup";
            btnSignup.Size = new Size(290, 45);
            btnSignup.TabIndex = 11;
            btnSignup.Text = "SIGN UP";
            btnSignup.UseVisualStyleBackColor = true;
            btnSignup.Click += button1_Click;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(311, 144);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(290, 23);
            txtPass.TabIndex = 10;
            // 
            // txtUser
            // 
            txtUser.Location = new Point(311, 84);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(290, 23);
            txtUser.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(311, 120);
            label5.Name = "label5";
            label5.Size = new Size(82, 21);
            label5.TabIndex = 8;
            label5.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(311, 60);
            label4.Name = "label4";
            label4.Size = new Size(87, 21);
            label4.TabIndex = 7;
            label4.Text = "Username";
            // 
            // txtConfirm
            // 
            txtConfirm.Location = new Point(311, 203);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PasswordChar = '*';
            txtConfirm.Size = new Size(290, 23);
            txtConfirm.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(311, 170);
            label1.Name = "label1";
            label1.Size = new Size(148, 21);
            label1.TabIndex = 14;
            label1.Text = "Confirm Password";
            // 
            // chkShow
            // 
            chkShow.AutoSize = true;
            chkShow.Location = new Point(311, 234);
            chkShow.Name = "chkShow";
            chkShow.Size = new Size(125, 19);
            chkShow.TabIndex = 15;
            chkShow.Text = "SHOW PASSWORD";
            chkShow.UseVisualStyleBackColor = true;
            chkShow.CheckedChanged += chkShow_CheckedChanged;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 396);
            Controls.Add(chkShow);
            Controls.Add(label1);
            Controls.Add(txtConfirm);
            Controls.Add(panel2);
            Controls.Add(btnSignup);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Controls.Add(label5);
            Controls.Add(label4);
            Name = "Register";
            Text = "Register";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private Label label2;
        private Label label3;
        private Button btnSignin;
        private Button btnSignup;
        private TextBox txtPass;
        private TextBox txtUser;
        private Label label5;
        private Label label4;
        private TextBox txtConfirm;
        private Label label1;
        private CheckBox chkShow;
    }
}