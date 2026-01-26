namespace Labyrinth_Editor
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
            panel1 = new Panel();
            label1 = new Label();
            button1 = new Button();
            Port_COM = new TextBox();
            Baud_rate = new TextBox();
            label2 = new Label();
            label3 = new Label();
            BorderButton = new Button();
            StartButton = new Button();
            FinishButton = new Button();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Location = new Point(152, 71);
            panel1.Name = "panel1";
            panel1.Size = new Size(512, 256);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            panel1.MouseDown += panel1_MouseDown;
            panel1.MouseMove += panel1_MouseMove;
            panel1.MouseUp += panel1_MouseUp;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(30, 15);
            label1.TabIndex = 1;
            label1.Text = "LOG";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(300, 415);
            button1.Name = "button1";
            button1.Size = new Size(170, 23);
            button1.TabIndex = 2;
            button1.Text = "Export to Device";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Port_COM
            // 
            Port_COM.Location = new Point(370, 357);
            Port_COM.Name = "Port_COM";
            Port_COM.Size = new Size(100, 23);
            Port_COM.TabIndex = 3;
            Port_COM.Text = "COM7";
            // 
            // Baud_rate
            // 
            Baud_rate.Location = new Point(370, 386);
            Baud_rate.Name = "Baud_rate";
            Baud_rate.Size = new Size(100, 23);
            Baud_rate.TabIndex = 4;
            Baud_rate.Text = "115200";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(300, 365);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 5;
            label2.Text = "Port COM";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(300, 394);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 6;
            label3.Text = "Baud Rate";
            // 
            // BorderButton
            // 
            BorderButton.Location = new Point(152, 42);
            BorderButton.Name = "BorderButton";
            BorderButton.Size = new Size(75, 23);
            BorderButton.TabIndex = 7;
            BorderButton.Text = "Border";
            BorderButton.UseVisualStyleBackColor = true;
            BorderButton.Click += BorderButton_Click;
            // 
            // StartButton
            // 
            StartButton.Location = new Point(233, 42);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(75, 23);
            StartButton.TabIndex = 8;
            StartButton.Text = "Start";
            StartButton.UseVisualStyleBackColor = true;
            StartButton.Click += StartButton_Click;
            // 
            // FinishButton
            // 
            FinishButton.Location = new Point(314, 42);
            FinishButton.Name = "FinishButton";
            FinishButton.Size = new Size(75, 23);
            FinishButton.TabIndex = 9;
            FinishButton.Text = "Finish";
            FinishButton.UseVisualStyleBackColor = true;
            FinishButton.Click += FinishButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(FinishButton);
            Controls.Add(StartButton);
            Controls.Add(BorderButton);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Baud_rate);
            Controls.Add(Port_COM);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button button1;
        private TextBox Port_COM;
        private TextBox Baud_rate;
        private Label label2;
        private Label label3;
        private Button BorderButton;
        private Button StartButton;
        private Button FinishButton;
    }
}
