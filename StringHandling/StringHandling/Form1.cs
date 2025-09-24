namespace StringHandling
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnParse_Click(object sender, EventArgs e)
        {
            string emailAddress = txtEmail.Text;

            for (int i = 0; i < emailAddress.Length; i++)
            {
                char c = emailAddress[i];
                if (c == ' ')
                {
                    emailAddress = emailAddress.Remove(i);
                }
            }

            if (emailAddress.IndexOf("@") == -1)
            {
                MessageBox.Show("Email must include an @ symbol.");
                return;
            }

            string username = emailAddress.Substring(0, emailAddress.IndexOf("@"));
            string domain = emailAddress.Substring(emailAddress.IndexOf("@") + 1);

            MessageBox.Show("User name: " + username + "\n" + "Domain name: " + domain);
        }

        private void btnFormat_Click(object sender, EventArgs e)
        {
            string message = "City, State, Zip: ";
            string state_uppercase = txtState.Text.ToUpper();
            string formatted_string = txtCity.Text + ", " + state_uppercase + ", " + txtZipCode.Text;

            message = message.Insert(message.Length, formatted_string);

            MessageBox.Show(message);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}