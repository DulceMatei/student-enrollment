namespace Proiect_tap
{
    partial class menu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            label2 = new Label();
            button4 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(260, 158);
            button1.Name = "button1";
            button1.Size = new Size(101, 51);
            button1.TabIndex = 0;
            button1.Text = "Studenti";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(369, 247);
            button2.Name = "button2";
            button2.Size = new Size(90, 55);
            button2.TabIndex = 1;
            button2.Text = "Inscrieri";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(260, 79);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 3;
            label1.Text = "Dule Matei Ionut";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(166, 46);
            label2.Name = "label2";
            label2.Size = new Size(293, 15);
            label2.TabIndex = 4;
            label2.Text = "Aplicatie pentru inscrierea studentilor dintr-o facultate";
            label2.Click += label2_Click;
            // 
            // button4
            // 
            button4.Location = new Point(166, 247);
            button4.Name = "button4";
            button4.Size = new Size(101, 55);
            button4.TabIndex = 5;
            button4.Text = "Specializari";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(642, 343);
            Controls.Add(button4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "menu";
            Text = "menu";
            Load += menu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label label1;
        private Label label2;
        private Button button4;
    }
}