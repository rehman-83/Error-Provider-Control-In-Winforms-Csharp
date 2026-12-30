using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Error_Provider_Control_In_Winforms_Csharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void usernameBox_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(usernameBox.Text))
            {
                usernameBox.Focus();
                errorProvider1.Icon = Properties.Resources.cross_48;
                // MessageBox.Show("please enter username!");
                errorProvider1.SetError(this.usernameBox, "please enter username!");

            }
            else
            {
                // errorProvider1.Clear();
                errorProvider1.Icon = Properties.Resources.done_48;

            }
        }

        private void passwordBox_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(passwordBox.Text))
            {
                passwordBox.Focus();
                errorProvider2.Icon = Properties.Resources.cross_48;

                // MessageBox.Show("please enter password!");
                errorProvider2.SetError(this.passwordBox, "please enter password!");

            }
            else
            {
                //errorProvider2.Clear();
                errorProvider2.Icon = Properties.Resources.done_48;

            }
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(usernameBox.Text))
            {
                usernameBox.Focus();

                // MessageBox.Show("please enter password!");
                errorProvider1.SetError(this.usernameBox, "please enter username!");

            }
            else if (string.IsNullOrEmpty(passwordBox.Text))
            {
                passwordBox.Focus();

                // MessageBox.Show("please enter password!");
                errorProvider2.SetError(this.passwordBox, "please enter password!");

            }
            else
            {
                MessageBox.Show("welcome (}---> comming soon...");



            }
        }

        
    }
}
