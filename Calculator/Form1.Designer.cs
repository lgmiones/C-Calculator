namespace Calculator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNumber = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button12 = new Button();
            button11 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button16 = new Button();
            button17 = new Button();
            button18 = new Button();
            button19 = new Button();
            SuspendLayout();
            // 
            // txtNumber
            // 
            txtNumber.Font = new Font("Consolas", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txtNumber.Location = new Point(12, 12);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(414, 64);
            txtNumber.TabIndex = 0;
            txtNumber.Text = "0";
            txtNumber.TextAlign = HorizontalAlignment.Right;
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(12, 82);
            button1.Name = "button1";
            button1.Size = new Size(99, 49);
            button1.TabIndex = 1;
            button1.Text = "AC";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnOperationClicked;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Location = new Point(117, 82);
            button2.Name = "button2";
            button2.Size = new Size(99, 49);
            button2.TabIndex = 2;
            button2.Text = "+/-";
            button2.UseVisualStyleBackColor = false;
            button2.Click += btnOperationClicked;
            // 
            // button3
            // 
            button3.BackColor = Color.Red;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Location = new Point(222, 82);
            button3.Name = "button3";
            button3.Size = new Size(99, 49);
            button3.TabIndex = 3;
            button3.Text = "%";
            button3.UseVisualStyleBackColor = false;
            button3.Click += btnOperationClicked;
            // 
            // button4
            // 
            button4.BackColor = Color.Red;
            button4.FlatStyle = FlatStyle.Popup;
            button4.Location = new Point(327, 82);
            button4.Name = "button4";
            button4.Size = new Size(99, 49);
            button4.TabIndex = 4;
            button4.Text = "/";
            button4.UseVisualStyleBackColor = false;
            button4.Click += btnOperationClicked;
            // 
            // button5
            // 
            button5.BackColor = Color.LightGray;
            button5.FlatStyle = FlatStyle.Popup;
            button5.Location = new Point(12, 137);
            button5.Name = "button5";
            button5.Size = new Size(99, 49);
            button5.TabIndex = 5;
            button5.Text = "7";
            button5.UseVisualStyleBackColor = false;
            button5.Click += btnNumberClicked;
            // 
            // button6
            // 
            button6.BackColor = Color.LightGray;
            button6.FlatStyle = FlatStyle.Popup;
            button6.Location = new Point(117, 137);
            button6.Name = "button6";
            button6.Size = new Size(99, 49);
            button6.TabIndex = 6;
            button6.Text = "8";
            button6.UseVisualStyleBackColor = false;
            button6.Click += btnNumberClicked;
            // 
            // button7
            // 
            button7.BackColor = Color.LightGray;
            button7.FlatStyle = FlatStyle.Popup;
            button7.Location = new Point(222, 137);
            button7.Name = "button7";
            button7.Size = new Size(99, 49);
            button7.TabIndex = 7;
            button7.Text = "9";
            button7.UseVisualStyleBackColor = false;
            button7.Click += btnNumberClicked;
            // 
            // button8
            // 
            button8.BackColor = Color.Red;
            button8.FlatStyle = FlatStyle.Popup;
            button8.Location = new Point(327, 137);
            button8.Name = "button8";
            button8.Size = new Size(99, 49);
            button8.TabIndex = 8;
            button8.Text = "*";
            button8.UseVisualStyleBackColor = false;
            button8.Click += btnOperationClicked;
            // 
            // button9
            // 
            button9.BackColor = Color.LightGray;
            button9.FlatStyle = FlatStyle.Popup;
            button9.Location = new Point(12, 192);
            button9.Name = "button9";
            button9.Size = new Size(99, 49);
            button9.TabIndex = 9;
            button9.Text = "4";
            button9.UseVisualStyleBackColor = false;
            button9.Click += btnNumberClicked;
            // 
            // button10
            // 
            button10.BackColor = Color.LightGray;
            button10.FlatStyle = FlatStyle.Popup;
            button10.Location = new Point(117, 192);
            button10.Name = "button10";
            button10.Size = new Size(99, 49);
            button10.TabIndex = 10;
            button10.Text = "5";
            button10.UseVisualStyleBackColor = false;
            button10.Click += btnNumberClicked;
            // 
            // button12
            // 
            button12.BackColor = Color.LightGray;
            button12.FlatStyle = FlatStyle.Popup;
            button12.Location = new Point(222, 192);
            button12.Name = "button12";
            button12.Size = new Size(99, 49);
            button12.TabIndex = 11;
            button12.Text = "6";
            button12.UseVisualStyleBackColor = false;
            button12.Click += btnNumberClicked;
            // 
            // button11
            // 
            button11.BackColor = Color.Red;
            button11.FlatStyle = FlatStyle.Popup;
            button11.Location = new Point(327, 192);
            button11.Name = "button11";
            button11.Size = new Size(99, 49);
            button11.TabIndex = 12;
            button11.Text = "+";
            button11.UseVisualStyleBackColor = false;
            button11.Click += btnOperationClicked;
            // 
            // button13
            // 
            button13.BackColor = Color.LightGray;
            button13.FlatStyle = FlatStyle.Popup;
            button13.Location = new Point(12, 302);
            button13.Name = "button13";
            button13.Size = new Size(204, 49);
            button13.TabIndex = 13;
            button13.Text = "0";
            button13.UseVisualStyleBackColor = false;
            button13.Click += btnNumberClicked;
            // 
            // button14
            // 
            button14.BackColor = Color.LightGray;
            button14.FlatStyle = FlatStyle.Popup;
            button14.Location = new Point(222, 247);
            button14.Name = "button14";
            button14.Size = new Size(99, 49);
            button14.TabIndex = 14;
            button14.Text = "3";
            button14.UseVisualStyleBackColor = false;
            button14.Click += btnNumberClicked;
            // 
            // button15
            // 
            button15.BackColor = Color.Red;
            button15.FlatStyle = FlatStyle.Popup;
            button15.Location = new Point(327, 247);
            button15.Name = "button15";
            button15.Size = new Size(99, 49);
            button15.TabIndex = 15;
            button15.Text = "-";
            button15.UseVisualStyleBackColor = false;
            button15.Click += btnOperationClicked;
            // 
            // button16
            // 
            button16.BackColor = Color.LightGray;
            button16.FlatStyle = FlatStyle.Popup;
            button16.Location = new Point(12, 247);
            button16.Name = "button16";
            button16.Size = new Size(99, 49);
            button16.TabIndex = 16;
            button16.Text = "1";
            button16.UseVisualStyleBackColor = false;
            button16.Click += btnNumberClicked;
            // 
            // button17
            // 
            button17.BackColor = Color.LightGray;
            button17.FlatStyle = FlatStyle.Popup;
            button17.Location = new Point(117, 247);
            button17.Name = "button17";
            button17.Size = new Size(99, 49);
            button17.TabIndex = 17;
            button17.Text = "2";
            button17.UseVisualStyleBackColor = false;
            button17.Click += btnNumberClicked;
            // 
            // button18
            // 
            button18.BackColor = Color.Red;
            button18.FlatStyle = FlatStyle.Popup;
            button18.Location = new Point(222, 302);
            button18.Name = "button18";
            button18.Size = new Size(99, 49);
            button18.TabIndex = 18;
            button18.Text = ".";
            button18.UseVisualStyleBackColor = false;
            button18.Click += btnOperationClicked;
            // 
            // button19
            // 
            button19.BackColor = Color.SandyBrown;
            button19.FlatStyle = FlatStyle.Popup;
            button19.Location = new Point(327, 302);
            button19.Name = "button19";
            button19.Size = new Size(99, 49);
            button19.TabIndex = 19;
            button19.Text = "=";
            button19.UseVisualStyleBackColor = false;
            button19.Click += btnOperationClicked;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(438, 377);
            Controls.Add(button19);
            Controls.Add(button18);
            Controls.Add(button17);
            Controls.Add(button16);
            Controls.Add(button15);
            Controls.Add(button14);
            Controls.Add(button13);
            Controls.Add(button11);
            Controls.Add(button12);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtNumber);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            Text = "C# Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumber;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button12;
        private Button button11;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button16;
        private Button button17;
        private Button button18;
        private Button button19;
    }
}
