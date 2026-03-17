using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_APP
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Get username and password from textboxes
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            //Check if username or password is emty
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return; //Stop Login Process
            }
            //Create database connection
            DBConnect db = new DBConnect();

            try
            {
                //Open database
                db.Open();
                string query = "SELECT * FROM users WHERE username" + "WHERE username=@username AND password=@password";
                //Create MYSQL Query
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection); 
                //Add Parameters to prevent SQL injection
                cmd.Parameters.AddWithValue("username", username);
                cmd.Parameters.AddWithValue("password", password);
                //Execute query and get results number
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose(); //Release command resources
                
                if (count == 1)
                {
                    MessageBox.Show("Login Succesful");
                    //Open Dashboard
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or Password");
                }
            }
            catch(Exception ex) 
            {
                    MessageBox.Show(ex.Message);

            }
            finally
            {
                db.Close();
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
