using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace amin_to
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Username = txtUser.Text.Trim();
            string Password = txtPass.Text.Trim();
            string ConfrimPassword = txtConfirm.Text.Trim();


            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty
             (Password) ||
             string.IsNullOrEmpty(ConfrimPassword))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "INSERT INTO students (Username, Password, ConfirmPassword) " + "VALUES (@Username, @Password, @ConfirmPassword)";

                MySql.Data.MySqlClient.MySqlCommand cmd =
                new MySql.Data.MySqlClient.MySqlCommand(query,
                db.Connection);

                cmd.Parameters.AddWithValue("@Username", Username);
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@ConfirmPassword", ConfrimPassword);

                cmd.ExecuteNonQuery();
                MessageBox.Show("SUCCESFULLY");



            }
            catch { }

        }
        
            
           
            
            

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnSignin_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShow.Checked)
            {
                chkShow.Checked = false; // show password
            }
            else
            {
                chkShow.Checked = true; // hide password
            }
        }
    }
}
