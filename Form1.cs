namespace VitalitySpace
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            String username = txtUserName.Text;
            String password = txtPassword.Text;

            if (username == "vitality" && password == "1234")
            {
                // MessageBox.Show("You have entered right username and password");

                this.Hide();
                Dashboard ds = new Dashboard();
                ds.Show();
            }

            else
            {
                MessageBox.Show("wrong username or password");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
