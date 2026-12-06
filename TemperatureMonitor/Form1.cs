namespace Events
{
    public partial class Form1 : Form
    {
        Thermostat thermostat = new Thermostat();

        public Form1()
        {
            InitializeComponent();
            Subscripe(thermostat);

        }
        void Subscripe(Thermostat thermostat)
        {
            thermostat.TemperatureChange += HandelChangeTemperature;
        }
        private void HandelChangeTemperature(object sender, TemperatureChangedArgs e)
        {

            lblOldTemprature.Text = e.OldTemperature + "°C".ToString();
            lblNewTemprature.Text = e.NewTemperature + "°C".ToString();
            lblDifference.Text = e.Diffrance + "°C".ToString();
            lblChangedDate.Text = DateTime.Now.ToString();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int Num = 0;
            if (int.TryParse(textBox1.Text, out Num))
            {
                thermostat.SetTemperatureChange(Num);
            }
            else
            {
              
                MessageBox.Show(
                    "Please enter a valid number",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (textBox1.Text == null)
            {
                MessageBox.Show(
                    "This field is required",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                ); textBox1.Focus();
            }
            }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }

}
