namespace Moreto_IT202WMLabAct2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnCalculate_Click(object? sender, EventArgs e)
        {
            try
            {
  
                if (!double.TryParse(textBox1.Text, out double num1))
                {
                    MessageBox.Show("Please enter a valid number in Number 1", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox1.Focus();
                    return;
                }

                if (!double.TryParse(textBox2.Text, out double num2))
                {
                    MessageBox.Show("Please enter a valid number in Number 2", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox2.Focus();
                    return;
                }

                if (!double.TryParse(textBox3.Text, out double num3))
                {
                    MessageBox.Show("Please enter a valid number in Number 3", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox3.Focus();
                    return;
                }

                double absNum1 = Math.Abs(num1);
                double absNum2 = Math.Abs(num2);
                double absNum3 = Math.Abs(num3);

                double sqrtNum1 = Math.Sqrt(num1 >= 0 ? num1 : double.NaN);
                double sqrtNum2 = Math.Sqrt(num2 >= 0 ? num2 : double.NaN);
                double sqrtNum3 = Math.Sqrt(num3 >= 0 ? num3 : double.NaN);

                double floorNum1 = Math.Floor(num1);
                double floorNum2 = Math.Floor(num2);
                double floorNum3 = Math.Floor(num3);

        
                double max = Math.Max(Math.Max(num1, num2), num3);
                double min = Math.Min(Math.Min(num1, num2), num3);

                double maxAbs = Math.Max(Math.Max(absNum1, absNum2), absNum3);
                double minAbs = Math.Min(Math.Min(absNum1, absNum2), absNum3);

                string results = $"INPUT VALUES:\n" +
                                $"Number 1: {num1}\n" +
                                $"Number 2: {num2}\n" +
                                $"Number 3: {num3}\n\n" +
                                $"ABSOLUTE VALUES:\n" +
                                $"Abs({num1}) = {absNum1}\n" +
                                $"Abs({num2}) = {absNum2}\n" +
                                $"Abs({num3}) = {absNum3}\n" +
                                $"Max Absolute: {maxAbs} | Min Absolute: {minAbs}\n\n" +
                                $"SQUARE ROOTS:\n" +
                                $"√{num1} = {(double.IsNaN(sqrtNum1) ? "Undefined (negative)" : sqrtNum1)}\n" +
                                $"√{num2} = {(double.IsNaN(sqrtNum2) ? "Undefined (negative)" : sqrtNum2)}\n" +
                                $"√{num3} = {(double.IsNaN(sqrtNum3) ? "Undefined (negative)" : sqrtNum3)}\n\n" +
                                $"FLOOR VALUES:\n" +
                                $"Floor({num1}) = {floorNum1}\n" +
                                $"Floor({num2}) = {floorNum2}\n" +
                                $"Floor({num3}) = {floorNum3}\n\n" +
                                $"MAXIMUM: {max} | MINIMUM: {min}";

                labelResult.Text = results;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
    
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            labelResult.Text = "";
            textBox1.Focus();
        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
         
            Application.Exit();
        }
    }
}
