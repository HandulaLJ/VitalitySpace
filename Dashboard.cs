using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq.Expressions;
using System.Text;
using System.Windows.Forms;
//using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using System.Data.SqlClient;

namespace VitalitySpace
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // This is a placeholder to stop the error
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // This is a placeholder to stop the error
        }



        private void Dashboard_Load(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            labelIndicator1.ForeColor = System.Drawing.Color.Red;
            labelIndicator2.ForeColor = System.Drawing.Color.Black;
            labelIndicator3.ForeColor = System.Drawing.Color.Black;
            labelIndicator4.ForeColor = System.Drawing.Color.Black;

            panel1.Visible = true;   // show Panel 1
            panel2.Visible = false;  // hide Panel 2
            panel1.BringToFront();   // ensure it appears above everything
            panel3.Visible = false;
            panel4.Visible = false;
        }

        private void btnAddDiagnosis_Click(object sender, EventArgs e)
        {

            labelIndicator2.ForeColor = System.Drawing.Color.Red;
            labelIndicator1.ForeColor = System.Drawing.Color.Black;
            labelIndicator3.ForeColor = System.Drawing.Color.Black;
            labelIndicator4.ForeColor = System.Drawing.Color.Black;

            panel1.Visible = false;  // hide Panel 1
            panel2.Visible = true;   // show Panel 2
            panel2.BringToFront();   // ensure it appears above everything
            panel3.Visible = false;
            panel4.Visible = false;
        }

        private void btnFullHistory_Click(object sender, EventArgs e)
        {
            panel3.Visible = true;
            panel3.BringToFront();
            /*panel1.Visible = false;
            panel2.Visible = false;
            panel4.Visible = false;*/
            try
            {
                string connStr = "server=127.0.0.1;database=vitalitydbaddpatient;user=root;password=Mafisa@12;";

                using (MySqlConnection con = new MySqlConnection(connStr))
                {
                    con.Open();

                    string sql = @"
                SELECT 
                    a.pid,
                    a.Name,
                    a.Contact,
                    m.Symptoms,
                    m.Diagnosis,
                    m.Medicines,
                    m.Ward,
                    m.Ward_Type
                FROM AddPatient a
                LEFT JOIN patientmore m ON a.pid = m.pid";

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView2.DataSource = dt;
                    dataGridView2.Dock = DockStyle.Fill;
                    dataGridView2.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        /* labelIndicator3.ForeColor = System.Drawing.Color.Red;
        labelIndicator2.ForeColor = System.Drawing.Color.Black;
        labelIndicator1.ForeColor = System.Drawing.Color.Black;
        labelIndicator4.ForeColor = System.Drawing.Color.Black;

        panel1.Visible = false;
        panel2.Visible = false;
        panel3.Visible = true;
        panel3.BringToFront() ;

        panel3.Visible = true;

        string connStr = "server=127.0.0.1;database=vitalitydbaddpatient;user=root;password=Mafisa@12;";

        using (MySqlConnection con = new MySqlConnection(connStr))
        {
            con.Open();

            string sql = "SELECT * FROM patientmore";

            MySqlDataAdapter da = new MySqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView2.Visible = true;
            dataGridView2.DataSource = dt;
        }*/
        // }

        /*MySqlConnection con = new MySqlConnection();
        con.ConnectionString = "server=127.0.0.1 ;database=vitalitydbaddpatient;uid=root;pwd=Mafisa@12;";

        MySqlCommand cmd = new MySqlCommand();
        cmd.Connection = con;
        cmd.CommandText = "SELECT * FROM vitalitydbaddpatient.addpatient inner join vitalitydbaddpatient.patientmore on vitalitydbaddpatient.addpatient.pid = vitalitydbaddpatient.patientmore.pid";
        MySqlDataAdapter DA = new MySqlDataAdapter(cmd);
        DataSet DS = new DataSet();
        DA.Fill(DS);

        dataGridView2.DataSource = DS.Tables[0];*/


        private void btnClinic_Click(object sender, EventArgs e)
        {
            labelIndicator4.ForeColor = System.Drawing.Color.Red;
            labelIndicator2.ForeColor = System.Drawing.Color.Black;
            labelIndicator3.ForeColor = System.Drawing.Color.Black;
            labelIndicator1.ForeColor = System.Drawing.Color.Black;

            panel4.Visible = true;
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;



        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        /*  private void Dashboard_Load(object sender, EventArgs e)
          {
              panel1.Visible = false;
              panel2.Visible = false;
              panel3.Visible = false;
          }*/

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string connStr = "server=127.0.0.1 ;database=vitalitydbaddpatient;uid=root;pwd=Mafisa@12;";
                MySqlConnection con = new MySqlConnection(connStr);
                con.Open();

                string sql = @"INSERT INTO AddPatient
        (Name, Full_Address, Contact, Age, Gender, Blood_Group, Major_Disease, pid)
        VALUES
        (@Name, @Address, @Contact, @Age, @Gender, @Blood, @Disease, @Pid)";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                cmd.Parameters.AddWithValue("@Gender", comboGender.Text);
                cmd.Parameters.AddWithValue("@Blood", txtBlood.Text);
                cmd.Parameters.AddWithValue("@Disease", txtAny.Text);
                cmd.Parameters.AddWithValue("@Pid", txtPid.Text);

                cmd.ExecuteNonQuery(); // ⭐ THIS SAVES
                con.Close();

                MessageBox.Show("Saved successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid data or invalid pid");
            }

            txtName.Clear();
            txtAddress.Clear();
            txtContact.Clear();
            txtAge.Clear();
            txtBlood.Clear();
            txtAny.Clear();
            txtPid.Clear();
            comboGender.ResetText();


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int pid))
                return;

            MySqlConnection con = new MySqlConnection(
                "server=127.0.0.1; database=vitalitydbaddpatient; user=root;password=Mafisa@12;");

            MySqlDataAdapter da = new MySqlDataAdapter(
                "SELECT * FROM AddPatient WHERE pid = " + pid, con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Clicked");
            try
            {
                if (!int.TryParse(textBox1.Text, out int pid))
                {
                    MessageBox.Show("Enter a valid PID");
                    return;
                }

                string connStr = "server=127.0.0.1;database=vitalitydbaddpatient;user=root;password=Mafisa@12;";

                using (MySqlConnection con = new MySqlConnection(connStr))
                {
                    con.Open();

                    // ✅ Optional: Check if PID exists first
                    string checkSql = "SELECT COUNT(*) FROM AddPatient WHERE pid = @pid";
                    MySqlCommand checkCmd = new MySqlCommand(checkSql, con);
                    checkCmd.Parameters.AddWithValue("@pid", pid);

                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (exists == 0)
                    {
                        MessageBox.Show("pid does not exist. Add patient first.");
                        return;
                    }

                    // ✅ Insert diagnosis
                    string sql = @"INSERT INTO patientmore 
            (pid, Symptoms, Diagnosis, Medicines, Ward, Ward_Type) 
            VALUES 
            (@pid, @sympt, @diag, @med, @ward, @wardType)";

                    MySqlCommand cmd = new MySqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@pid", pid);
                    cmd.Parameters.AddWithValue("@sympt", txtBxSymptoms.Text);
                    cmd.Parameters.AddWithValue("@diag", txtBxDiagnosis.Text);
                    cmd.Parameters.AddWithValue("@med", txtBxMedicines.Text);
                    cmd.Parameters.AddWithValue("@ward", comboBxWard.Text);
                    cmd.Parameters.AddWithValue("@wardType", comboBxWardType.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Diagnosis added to existing patient!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message); // 🔥 REAL ERROR
            }




        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int pid))
                return;

            MySqlConnection con = new MySqlConnection(
                "server=127.0.0.1; database=vitalitydbaddpatient; user=root;password=Mafisa@12;");

            MySqlDataAdapter da = new MySqlDataAdapter(
                "SELECT * FROM AddPatient WHERE pid = " + pid, con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        /*   private void button1_Click_1(object sender, EventArgs e)
           {
               try
               {
                   int pid = Convert.ToInt32(textBox1.Text);
                   String sympt = txtBxSymptoms.Text;
                   String diag = txtBxDiagnosis.Text;
                   String medicine = txtBxMedicines.Text;
                   String ward = comboBxWard.Text;
                   String wardType = comboBxWardType.Text;

                   MySqlConnection con = new MySqlConnection(
                   "server=127.0.0.1; database=VitalityDB; user=root;password=Mafisa@12;");

                   MySqlDataAdapter da = new MySqlDataAdapter(
                       "insert into PatientMore values (" + pid + ", '" + sympt + "','" + diag + "','" + medicine + "','" + ward + "','" + wardType + "',)" + pid, con);

                   DataTable dt = new DataTable();
                   da.Fill(dt);

               }

               catch (Exception)
               {
                   MessageBox.Show("Any field is empty 'OR' Data is in WRONG format.");
               }
               MessageBox.Show("Data Saved");
           }
        */
        private void btnSave_Click_1(object sender, EventArgs e)
        {
            try
            {
                string connStr = "server=127.0.0.1;database=vitalitydbaddpatient;uid=root;pwd=Mafisa@12;";
                MySqlConnection con = new MySqlConnection(connStr);
                con.Open();

                string sql = @"INSERT INTO AddPatient
        (Name, Full_Address, Contact, Age, Gender, Blood_Group, Major_Disease, pid)
        VALUES
        (@Name, @Address, @Contact, @Age, @Gender, @Blood, @Disease, @Pid)";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                cmd.Parameters.AddWithValue("@Gender", comboGender.Text);
                cmd.Parameters.AddWithValue("@Blood", txtBlood.Text);
                cmd.Parameters.AddWithValue("@Disease", txtAny.Text);
                cmd.Parameters.AddWithValue("@Pid", txtPid.Text);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Saved successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid data or invalid pid");
            }

            txtName.Clear();
            txtAddress.Clear();
            txtContact.Clear();
            txtAge.Clear();
            txtBlood.Clear();
            txtAny.Clear();
            txtPid.Clear();
            comboGender.ResetText();

        }

        private void button2_Click(object sender, EventArgs e)
        {

            /* {
                 try
                 {
                     string connStr = "server=127.0.0.1;database=vitalitydbaddpatient;user=root;password=Mafisa@12;";

                     using (MySqlConnection con = new MySqlConnection(connStr))
                     {
                         con.Open();

                         // ⚠️ IMPORTANT: use a dedicated search textbox if possible
                         string keyword = textBox1.Text;

                         string query = @"
                 SELECT * FROM AddPatient 
                 WHERE 
                     Name LIKE @kw OR 
                     Contact LIKE @kw OR 
                     pid LIKE @kw";

                         MySqlCommand cmd = new MySqlCommand(query, con);
                         cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                         MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                         DataTable dt = new DataTable();
                         da.Fill(dt);

                         dataGridView1.DataSource = dt;
                     }
                 }
                 catch (Exception ex)
                 {
                     MessageBox.Show("Search error: " + ex.Message);
                 }*/
        }
    
       // }
        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}

 