namespace latihan_desktop_application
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
            label1 = new Label();
            label2 = new Label();
            username_input = new TextBox();
            password_input = new TextBox();
            submit_button = new Button();
            password_alert = new Label();
            username_alert = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(504, 167);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(374, 97);
            label2.Name = "label2";
            label2.Size = new Size(705, 106);
            label2.TabIndex = 3;
            label2.Text = "Restaurant Sunda";
            label2.Click += label2_Click;
            // 
            // username_input
            // 
            username_input.Location = new Point(480, 247);
            username_input.Name = "username_input";
            username_input.PlaceholderText = "Email";
            username_input.Size = new Size(499, 27);
            username_input.TabIndex = 4;
            username_input.TextChanged += username_input_TextChanged;
            // 
            // password_input
            // 
            password_input.Location = new Point(480, 310);
            password_input.Name = "password_input";
            password_input.PlaceholderText = "Password";
            password_input.Size = new Size(499, 27);
            password_input.TabIndex = 5;
            password_input.TextChanged += password_input_TextChanged;
            // 
            // submit_button
            // 
            submit_button.BackColor = Color.DodgerBlue;
            submit_button.Cursor = Cursors.Hand;
            submit_button.ForeColor = Color.White;
            submit_button.Location = new Point(480, 386);
            submit_button.Name = "submit_button";
            submit_button.Size = new Size(499, 42);
            submit_button.TabIndex = 6;
            submit_button.Text = "Submit";
            submit_button.UseVisualStyleBackColor = false;
            submit_button.Click += submit_button_Click;
            // 
            // password_alert
            // 
            password_alert.AutoSize = true;
            password_alert.ForeColor = Color.Red;
            password_alert.Location = new Point(480, 340);
            password_alert.Name = "password_alert";
            password_alert.Size = new Size(0, 20);
            password_alert.TabIndex = 7;
            password_alert.Click += label3_Click_1;
            // 
            // username_alert
            // 
            username_alert.AutoSize = true;
            username_alert.ForeColor = Color.Red;
            username_alert.Location = new Point(480, 277);
            username_alert.Name = "username_alert";
            username_alert.Size = new Size(0, 20);
            username_alert.TabIndex = 8;
            username_alert.Click += username_alert_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1400, 732);
            Controls.Add(username_alert);
            Controls.Add(password_alert);
            Controls.Add(submit_button);
            Controls.Add(password_input);
            Controls.Add(username_input);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "Form1";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - Restaurant Sunda";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox username_input;
        private TextBox password_input;
        private Button submit_button;
        private Label password_alert;
        private Label username_alert;
    }
}
