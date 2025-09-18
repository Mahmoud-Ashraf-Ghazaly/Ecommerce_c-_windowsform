namespace Ecommerce.Presentaion
{
    partial class Registerform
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
            rightPanel = new Panel();
            lblConfirmError = new Label();
            lblPasswordError = new Label();
            lblEmailError = new Label();
            lblNameError = new Label();
            label1 = new Label();
            conform = new TextBox();
            button1 = new Button();
            lblCredentialsInfo = new Label();
            lblName = new Label();
            name = new TextBox();
            lblEmail = new Label();
            email = new TextBox();
            lblPassword = new Label();
            Password = new TextBox();
            btnRegister = new Button();
            lblTitle = new Label();
            lblGeneralInfo = new Label();
            leftPanel = new Panel();
            pictureBox1 = new PictureBox();
            rightPanel.SuspendLayout();
            leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // rightPanel
            // 
            rightPanel.BackColor = Color.FromArgb(20, 120, 120);
            rightPanel.Controls.Add(lblConfirmError);
            rightPanel.Controls.Add(lblPasswordError);
            rightPanel.Controls.Add(lblEmailError);
            rightPanel.Controls.Add(lblNameError);
            rightPanel.Controls.Add(label1);
            rightPanel.Controls.Add(conform);
            rightPanel.Controls.Add(button1);
            rightPanel.Controls.Add(lblCredentialsInfo);
            rightPanel.Controls.Add(lblName);
            rightPanel.Controls.Add(name);
            rightPanel.Controls.Add(lblEmail);
            rightPanel.Controls.Add(email);
            rightPanel.Controls.Add(lblPassword);
            rightPanel.Controls.Add(Password);
            rightPanel.Controls.Add(btnRegister);
            rightPanel.Location = new Point(450, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Size = new Size(450, 520);
            rightPanel.TabIndex = 3;
            // 
            // lblConfirmError
            // 
            lblConfirmError.AutoSize = true;
            lblConfirmError.ForeColor = Color.Red;
            lblConfirmError.Location = new Point(94, 420);
            lblConfirmError.Name = "lblConfirmError";
            lblConfirmError.Size = new Size(0, 20);
            lblConfirmError.TabIndex = 16;
            // 
            // lblPasswordError
            // 
            lblPasswordError.AutoSize = true;
            lblPasswordError.ForeColor = Color.Red;
            lblPasswordError.Location = new Point(110, 315);
            lblPasswordError.Name = "lblPasswordError";
            lblPasswordError.Size = new Size(0, 20);
            lblPasswordError.TabIndex = 15;
            // 
            // lblEmailError
            // 
            lblEmailError.AutoSize = true;
            lblEmailError.ForeColor = Color.Red;
            lblEmailError.Location = new Point(134, 221);
            lblEmailError.Name = "lblEmailError";
            lblEmailError.Size = new Size(0, 20);
            lblEmailError.TabIndex = 14;
            // 
            // lblNameError
            // 
            lblNameError.AutoSize = true;
            lblNameError.Location = new Point(134, 133);
            lblNameError.Name = "lblNameError";
            lblNameError.Size = new Size(0, 20);
            lblNameError.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(50, 346);
            label1.Name = "label1";
            label1.Size = new Size(156, 23);
            label1.TabIndex = 12;
            label1.Text = "ConformPassword";
            // 
            // conform
            // 
            conform.Font = new Font("Segoe UI", 12F);
            conform.Location = new Point(50, 372);
            conform.Name = "conform";
            conform.Size = new Size(350, 34);
            conform.TabIndex = 11;
            conform.UseSystemPasswordChar = true;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ButtonFace;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(20, 120, 120);
            button1.Location = new Point(241, 453);
            button1.Name = "button1";
            button1.Size = new Size(150, 45);
            button1.TabIndex = 10;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lblCredentialsInfo
            // 
            lblCredentialsInfo.AutoSize = true;
            lblCredentialsInfo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCredentialsInfo.ForeColor = Color.White;
            lblCredentialsInfo.Location = new Point(69, 9);
            lblCredentialsInfo.Name = "lblCredentialsInfo";
            lblCredentialsInfo.Size = new Size(287, 32);
            lblCredentialsInfo.TabIndex = 0;
            lblCredentialsInfo.Text = "Credentials Information";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.Location = new Point(50, 59);
            lblName.Name = "lblName";
            lblName.Size = new Size(57, 23);
            lblName.TabIndex = 1;
            lblName.Text = "Name";
            // 
            // name
            // 
            name.Font = new Font("Segoe UI", 12F);
            name.Location = new Point(50, 96);
            name.Name = "name";
            name.Size = new Size(350, 34);
            name.TabIndex = 2;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmail.ForeColor = Color.White;
            lblEmail.Location = new Point(50, 146);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 23);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            // 
            // email
            // 
            email.Font = new Font("Segoe UI", 12F);
            email.Location = new Point(50, 183);
            email.Name = "email";
            email.Size = new Size(350, 34);
            email.TabIndex = 4;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.ForeColor = Color.White;
            lblPassword.Location = new Point(50, 241);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(85, 23);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password";
            // 
            // Password
            // 
            Password.Font = new Font("Segoe UI", 12F);
            Password.Location = new Point(50, 278);
            Password.Name = "Password";
            Password.Size = new Size(350, 34);
            Password.TabIndex = 6;
            Password.UseSystemPasswordChar = true;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(240, 240, 240);
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRegister.ForeColor = Color.FromArgb(20, 120, 120);
            btnRegister.Location = new Point(33, 453);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(150, 45);
            btnRegister.TabIndex = 8;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(20, 120, 120);
            lblTitle.Location = new Point(-17, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(464, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Register";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGeneralInfo
            // 
            lblGeneralInfo.AutoSize = true;
            lblGeneralInfo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblGeneralInfo.ForeColor = Color.FromArgb(20, 120, 120);
            lblGeneralInfo.Location = new Point(161, 59);
            lblGeneralInfo.Name = "lblGeneralInfo";
            lblGeneralInfo.Size = new Size(95, 32);
            lblGeneralInfo.TabIndex = 0;
            lblGeneralInfo.Text = "Join us";
            // 
            // leftPanel
            // 
            leftPanel.BackColor = Color.White;
            leftPanel.Controls.Add(pictureBox1);
            leftPanel.Controls.Add(lblTitle);
            leftPanel.Controls.Add(lblGeneralInfo);
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Size = new Size(450, 520);
            leftPanel.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.login;
            pictureBox1.Location = new Point(-15, 128);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(465, 322);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // Registerform
            // 
            BackColor = Color.White;
            ClientSize = new Size(900, 520);
            Controls.Add(leftPanel);
            Controls.Add(rightPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Registerform";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Register";
            rightPanel.ResumeLayout(false);
            rightPanel.PerformLayout();
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel rightPanel;
        private Label lblTitle;
        private Label lblCredentialsInfo;
        private Label lblName;
        private TextBox name;
        private Label lblEmail;
        private TextBox email;
        private Label lblPassword;
        private TextBox Password;
        private Button btnRegister;
        private Label lblGeneralInfo;
        private Panel leftPanel;
        private PictureBox pictureBox1;
        private Label label1;
        private TextBox conform;
        private Button button1;
        private Label lblConfirmError;
        private Label lblPasswordError;
        private Label lblEmailError;
        private Label lblNameError;
    }
}
