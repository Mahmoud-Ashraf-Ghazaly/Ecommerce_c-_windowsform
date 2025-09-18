namespace Ecommerce.Presentaion
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            lbl_email = new Label();
            lbl_password = new Label();
            label1 = new Label();
            lbl_createAccount = new Label();
            panel3 = new Panel();
            labe2 = new Label();
            lab1 = new Label();
            lab3 = new Label();
            email = new TextBox();
            password = new TextBox();
            cbtn_login = new Button();
            label2 = new Label();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // lbl_email
            // 
            lbl_email.AutoSize = true;
            lbl_email.BackColor = Color.White;
            lbl_email.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_email.Location = new Point(105, 156);
            lbl_email.Name = "lbl_email";
            lbl_email.Size = new Size(51, 20);
            lbl_email.TabIndex = 0;
            lbl_email.Text = " Email";
            // 
            // lbl_password
            // 
            lbl_password.AutoSize = true;
            lbl_password.BackColor = Color.White;
            lbl_password.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_password.Location = new Point(105, 254);
            lbl_password.Name = "lbl_password";
            lbl_password.Size = new Size(76, 20);
            lbl_password.TabIndex = 1;
            lbl_password.Text = "Password";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(157, 58);
            label1.Name = "label1";
            label1.Size = new Size(127, 54);
            label1.TabIndex = 6;
            label1.Text = "Login";
            // 
            // lbl_createAccount
            // 
            lbl_createAccount.AutoSize = true;
            lbl_createAccount.BackColor = Color.White;
            lbl_createAccount.Cursor = Cursors.Hand;
            lbl_createAccount.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            lbl_createAccount.ForeColor = Color.OrangeRed;
            lbl_createAccount.Location = new Point(290, 493);
            lbl_createAccount.Name = "lbl_createAccount";
            lbl_createAccount.Size = new Size(85, 28);
            lbl_createAccount.TabIndex = 8;
            lbl_createAccount.Text = "Sign Up";
            lbl_createAccount.Click += lbl_createAccount_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(label2);
            panel3.Controls.Add(labe2);
            panel3.Controls.Add(lab1);
            panel3.Controls.Add(lab3);
            panel3.Controls.Add(email);
            panel3.Controls.Add(password);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(cbtn_login);
            panel3.Controls.Add(lbl_createAccount);
            panel3.Controls.Add(lbl_email);
            panel3.Controls.Add(lbl_password);
            panel3.Location = new Point(251, 36);
            panel3.Name = "panel3";
            panel3.Size = new Size(469, 601);
            panel3.TabIndex = 12;
            panel3.Paint += panel3_Paint;
            // 
            // labe2
            // 
            labe2.AutoSize = true;
            labe2.ForeColor = Color.Red;
            labe2.Location = new Point(199, 316);
            labe2.Name = "labe2";
            labe2.Size = new Size(0, 20);
            labe2.TabIndex = 23;
            // 
            // lab1
            // 
            lab1.AutoSize = true;
            lab1.ForeColor = Color.Red;
            lab1.Location = new Point(199, 227);
            lab1.Name = "lab1";
            lab1.Size = new Size(0, 20);
            lab1.TabIndex = 22;
            // 
            // lab3
            // 
            lab3.AutoSize = true;
            lab3.ForeColor = Color.Red;
            lab3.Location = new Point(199, 367);
            lab3.Name = "lab3";
            lab3.Size = new Size(0, 20);
            lab3.TabIndex = 21;
            // 
            // email
            // 
            email.Location = new Point(105, 188);
            email.Name = "email";
            email.Size = new Size(254, 27);
            email.TabIndex = 20;
            // 
            // password
            // 
            password.Location = new Point(105, 277);
            password.Name = "password";
            password.PasswordChar = '*';
            password.Size = new Size(254, 27);
            password.TabIndex = 19;
            password.UseSystemPasswordChar = true;
            // 
            // cbtn_login
            // 
            cbtn_login.BackColor = Color.FromArgb(0, 124, 127);
            cbtn_login.BackgroundImage = (Image)resources.GetObject("cbtn_login.BackgroundImage");
            cbtn_login.FlatStyle = FlatStyle.Flat;
            cbtn_login.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cbtn_login.ForeColor = Color.White;
            cbtn_login.Location = new Point(150, 390);
            cbtn_login.Name = "cbtn_login";
            cbtn_login.Size = new Size(145, 45);
            cbtn_login.TabIndex = 17;
            cbtn_login.Text = "Login";
            cbtn_login.UseVisualStyleBackColor = false;
            cbtn_login.Click += cbtn_login_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 124, 127);
            label2.Location = new Point(59, 493);
            label2.Name = "label2";
            label2.Size = new Size(236, 28);
            label2.TabIndex = 13;
            label2.Text = "Don't Have an account?";
            label2.Click += label2_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 120, 120);
            ClientSize = new Size(999, 663);
            Controls.Add(panel3);
            Cursor = Cursors.Default;
            Name = "Login";
            Text = "Login";
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lbl_email;
        private Label lbl_password;
        private Label label1;
        private Label lbl_createAccount;
        private Panel panel3;
        private Button cbtn_login;
        private Label lab1;
        private Label lab3;
        private TextBox email;
        private TextBox password;
        private Label labe2;
        private Label label2;
    }
}
