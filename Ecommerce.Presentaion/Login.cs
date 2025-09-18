using Autofac;
using Ecommerce.Application.Helper;
using Ecommerce.Application.Services.Authservices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Ecommerce.Presentaion
{
    public partial class Login : Form
    {
        private readonly ILoginservice loginservice;
        public Login()
        {
            InitializeComponent();
            var bulider = Autofac.inject();
            loginservice = bulider.Resolve<ILoginservice>();
        }

        private void cbtn_login_Click(object sender, EventArgs e)
        {
            lab1.Text = "";
            labe2.Text = "";
            lab3.Text = "";
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(email.Text))
            {
                lab1.Text = "email is Required";
                isValid = false;
            }
            if (string.IsNullOrWhiteSpace(password.Text))
            {
                labe2.Text = "password is Required";
                isValid = false;
            }
            if (isValid)
            {


                if (loginservice.login(email.Text, password.Text))
                {
                    var user = loginservice.CheckRole(email.Text);
                    SessionMangment.Login(user);
                    if (user.Role == true)
                    {
                        this.Hide();
                        AdminDashbourd admin = new AdminDashbourd();
                        admin.Show();

                    }
                    else
                    {
                        this.Hide();
                        UserDashbourd user1 = new UserDashbourd();
                        user1.Show();

                    }
                }
                else
                {

                    lab3.Text = "password or email isn't correct";
                }
            }

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lbl_createAccount_Click(object sender, EventArgs e)
        {
            //this.Hide();
            Registerform regster = new Registerform();
            regster.Show();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
