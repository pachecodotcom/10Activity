using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace UserNamespace
{
    public partial class Form1 : Form
    {
        private Administrator currentAdmin;

        public Form1()
        {
            InitializeComponent();

            currentAdmin = new Administrator("jb", "Admin123", "password123");
            UpdateAdminDisplay();
        }

        private void UpdateAdminDisplay()
        {
            lblAdminInfo.Text = "Session initialized successfully.";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (currentAdmin.verifyLogin(txtLoginId.Text, txtLoginPass.Text))
            {
                MessageBox.Show("Verification successful! Entry logged.", "Authorized", MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblAdminInfo.Text = "Admin Name: " + currentAdmin.AdminName + "\nUser ID: " + txtLoginId.Text;
            }
            else
            {
                MessageBox.Show("Credentials did not match any local profile.", "Authentication Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateName_Click(object sender, EventArgs e)
        {
            if (txtNewName.Text != "")
            {
                currentAdmin.updateAdminName(txtNewName.Text);

                lblAdminInfo.Text = "Admin Name: " + currentAdmin.AdminName + "\nUser ID: " + txtLoginId.Text;

                txtNewName.Clear();
                MessageBox.Show("Account profile title altered.", "Record Modified", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("The descriptive text region is blank.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.Text != "")
            {
                currentAdmin.updatePassword(txtNewPassword.Text);
                txtNewPassword.Clear();
                MessageBox.Show("Security key combination rewritten.", "Record Modified", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("The credential code slot cannot be blank.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdateId_Click(object sender, EventArgs e)
        {
            if (txtNewId.Text != "")
            {
                currentAdmin.updateUserId(txtNewId.Text);

                lblAdminInfo.Text = "Admin Name: " + currentAdmin.AdminName + "\nUser ID: " + txtNewId.Text;

                txtNewId.Clear();
                MessageBox.Show("Unique system login identifier shifted.", "Record Modified", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("The primary identity field lacks valid data.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
