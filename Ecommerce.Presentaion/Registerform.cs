using Autofac;
using Ecommerce.Application.Services.Authservices;
using Ecommerce.Context;
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Ecommerce.Presentaion
{
    public partial class Registerform : Form
    {
        public Registerform()
        {
            InitializeComponent();

            var bulider = Autofac.inject();
            registerservice = bulider.Resolve<IRegisterservice>();
        }
        private readonly IRegisterservice registerservice;
        private void btnRegister_Click(object sender, EventArgs e)
        {
         
            lblNameError.Text = "";
            lblEmailError.Text = "";
            lblPasswordError.Text = "";
            lblConfirmError.Text = "";

            bool isValid = true;

       
            if (string.IsNullOrWhiteSpace(name.Text))
            {
                lblNameError.Text = "Name is Required";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(email.Text))
            {
                lblEmailError.Text = "email is Required";
                isValid = false;
            }

            else
            {
                string pattern = @"^[a-zA-Z0-9]+@(gmail|yahoo)\.com$";
                if (!Regex.IsMatch(email.Text, pattern))
                {
                    lblEmailError.Text = "Email isn't vaild";
                    isValid = false;
                }
                else if (registerservice.IsEmailExists(email.Text.ToString()))
                {
                    lblEmailError.Text = "email is Already used";
                }

            }

            if (string.IsNullOrWhiteSpace(Password.Text))
            {
                lblPasswordError.Text = "Password is Required";
                isValid = false;
            }
            else if (Password.Text.Length < 8 || Password.Text.Length > 18)
            {
                lblPasswordError.Text = "Password must be between 8 And 18 character";
                isValid = false;
            }

            if (Password.Text != conform.Text)
            {
                lblConfirmError.Text = "password isn't match";
                isValid = false;
            }

            if (isValid)
            {
                User user = new User()
                {
                    Name = name.Text,
                    Email = email.Text,
                    Password = Password.Text
                };

                registerservice.Registeration(user);
                MessageBox.Show("Registration Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                this.Hide();
                Login loginForm = new Login();
                loginForm.Show();

            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login loginForm = new Login();
            loginForm.Show();
        }
    }
}
