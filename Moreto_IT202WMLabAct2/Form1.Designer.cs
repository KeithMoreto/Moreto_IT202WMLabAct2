namespace Moreto_IT202WMLabAct2
{
    partial class Form1
    {
     
        private System.ComponentModel.IContainer components = null;

      
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            labelResult = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            labelTitle = new Label();

            SuspendLayout();

  
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            labelTitle.Location = new Point(250, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(300, 32);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Math Functions Calculator";

            label1.AutoSize = true;
            label1.Location = new Point(50, 70);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 1;
            label1.Text = "Number 1:";


            textBox1.Location = new Point(150, 70);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 23);
            textBox1.TabIndex = 2;

            label2.AutoSize = true;
            label2.Location = new Point(50, 110);
            label2.Name = "label2";
            label2.Size = new Size(76, 15);
            label2.TabIndex = 3;
            label2.Text = "Number 2:";

            textBox2.Location = new Point(150, 110);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 23);
            textBox2.TabIndex = 4;


            label3.AutoSize = true;
            label3.Location = new Point(50, 150);
            label3.Name = "label3";
            label3.Size = new Size(76, 15);
            label3.TabIndex = 5;
            label3.Text = "Number 3:";


            textBox3.Location = new Point(150, 150);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(150, 23);
            textBox3.TabIndex = 6;


            btnCalculate.Location = new Point(150, 200);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(150, 40);
            btnCalculate.TabIndex = 7;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += BtnCalculate_Click;


            btnClear.Location = new Point(320, 200);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(150, 40);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;

            btnExit.Location = new Point(490, 200);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(150, 40);
            btnExit.TabIndex = 9;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += BtnExit_Click;

            labelResult.AutoSize = false;
            labelResult.BorderStyle = BorderStyle.FixedSingle;
            labelResult.Location = new Point(50, 280);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(700, 120);
            labelResult.TabIndex = 10;
            labelResult.Text = "";

            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelTitle);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(textBox3);
            Controls.Add(btnCalculate);
            Controls.Add(btnClear);
            Controls.Add(btnExit);
            Controls.Add(labelResult);
            Name = "Form1";
            Text = "Math Functions Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label labelResult;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label labelTitle;
    }
}
