namespace ExpenceTracker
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panel1 = new Panel();
            login_signup = new Guna.UI2.WinForms.Guna2Button();
            label6 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            close = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            login_btn = new Guna.UI2.WinForms.Guna2Button();
            login_showpassword = new Guna.UI2.WinForms.Guna2CheckBox();
            login_username = new Guna.UI2.WinForms.Guna2TextBox();
            login_password = new Guna.UI2.WinForms.Guna2TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(49, 121, 84);
            panel1.Controls.Add(login_signup);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(294, 509);
            panel1.TabIndex = 0;
            // 
            // login_signup
            // 
            login_signup.BorderColor = Color.White;
            login_signup.BorderRadius = 24;
            login_signup.CustomizableEdges = customizableEdges1;
            login_signup.DisabledState.BorderColor = Color.DarkGray;
            login_signup.DisabledState.CustomBorderColor = Color.DarkGray;
            login_signup.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            login_signup.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            login_signup.FillColor = Color.Transparent;
            login_signup.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            login_signup.ForeColor = Color.Black;
            login_signup.Location = new Point(21, 459);
            login_signup.Name = "login_signup";
            login_signup.ShadowDecoration.CustomizableEdges = customizableEdges2;
            login_signup.Size = new Size(214, 45);
            login_signup.TabIndex = 12;
            login_signup.Text = "SIGN UP";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(46, 431);
            label6.Name = "label6";
            label6.Size = new Size(150, 25);
            label6.TabIndex = 12;
            label6.Text = "REGISTER HERE";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(3, 237);
            label2.Name = "label2";
            label2.Size = new Size(279, 25);
            label2.TabIndex = 1;
            label2.Text = "Income and Expence Tracker";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(80, 110);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // close
            // 
            close.AutoSize = true;
            close.BackColor = Color.Transparent;
            close.Cursor = Cursors.Hand;
            close.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            close.Location = new Point(582, 0);
            close.Name = "close";
            close.Size = new Size(20, 21);
            close.TabIndex = 1;
            close.Text = "X";
            close.Click += close_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(319, 86);
            label3.Name = "label3";
            label3.Size = new Size(84, 25);
            label3.TabIndex = 2;
            label3.Text = "SIGN IN";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(319, 169);
            label4.Name = "label4";
            label4.Size = new Size(90, 21);
            label4.TabIndex = 3;
            label4.Text = "UserName";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(319, 262);
            label5.Name = "label5";
            label5.Size = new Size(82, 21);
            label5.TabIndex = 4;
            label5.Text = "Password";
            // 
            // login_btn
            // 
            login_btn.BorderColor = Color.White;
            login_btn.BorderRadius = 24;
            login_btn.CustomizableEdges = customizableEdges3;
            login_btn.DisabledState.BorderColor = Color.DarkGray;
            login_btn.DisabledState.CustomBorderColor = Color.DarkGray;
            login_btn.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            login_btn.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            login_btn.FillColor = Color.FromArgb(49, 121, 84);
            login_btn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            login_btn.ForeColor = Color.White;
            login_btn.Location = new Point(319, 347);
            login_btn.Name = "login_btn";
            login_btn.ShadowDecoration.CustomizableEdges = customizableEdges4;
            login_btn.Size = new Size(133, 45);
            login_btn.TabIndex = 8;
            login_btn.Text = "Login";
            // 
            // login_showpassword
            // 
            login_showpassword.AutoSize = true;
            login_showpassword.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            login_showpassword.CheckedState.BorderRadius = 0;
            login_showpassword.CheckedState.BorderThickness = 0;
            login_showpassword.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            login_showpassword.Location = new Point(460, 328);
            login_showpassword.Name = "login_showpassword";
            login_showpassword.Size = new Size(108, 19);
            login_showpassword.TabIndex = 9;
            login_showpassword.Text = "Show Password";
            login_showpassword.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            login_showpassword.UncheckedState.BorderRadius = 0;
            login_showpassword.UncheckedState.BorderThickness = 0;
            login_showpassword.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            // 
            // login_username
            // 
            login_username.BorderColor = Color.FromArgb(49, 121, 84);
            login_username.BorderRadius = 12;
            login_username.CustomizableEdges = customizableEdges5;
            login_username.DefaultText = "";
            login_username.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            login_username.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            login_username.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            login_username.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            login_username.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            login_username.Font = new Font("Segoe UI", 9F);
            login_username.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            login_username.Location = new Point(319, 193);
            login_username.Name = "login_username";
            login_username.PlaceholderText = "";
            login_username.SelectedText = "";
            login_username.ShadowDecoration.CustomizableEdges = customizableEdges6;
            login_username.Size = new Size(249, 36);
            login_username.TabIndex = 10;
            // 
            // login_password
            // 
            login_password.BorderColor = Color.FromArgb(49, 121, 84);
            login_password.BorderRadius = 12;
            login_password.CustomizableEdges = customizableEdges7;
            login_password.DefaultText = "";
            login_password.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            login_password.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            login_password.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            login_password.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            login_password.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            login_password.Font = new Font("Segoe UI", 9F);
            login_password.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            login_password.Location = new Point(319, 286);
            login_password.Name = "login_password";
            login_password.PlaceholderText = "";
            login_password.SelectedText = "";
            login_password.ShadowDecoration.CustomizableEdges = customizableEdges8;
            login_password.Size = new Size(249, 36);
            login_password.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(601, 509);
            Controls.Add(login_password);
            Controls.Add(login_username);
            Controls.Add(login_showpassword);
            Controls.Add(login_btn);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(close);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private PictureBox pictureBox1;
        private Label close;
        private Label label3;
        private Label label4;
        private Label label5;
        private Guna.UI2.WinForms.Guna2Button login_btn;
        private Guna.UI2.WinForms.Guna2CheckBox login_showpassword;
        private Label label6;
        private Guna.UI2.WinForms.Guna2TextBox login_username;
        private Guna.UI2.WinForms.Guna2TextBox login_password;
        private Guna.UI2.WinForms.Guna2Button login_signup;
    }
}
