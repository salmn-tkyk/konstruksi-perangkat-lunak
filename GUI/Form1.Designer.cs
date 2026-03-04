namespace GUI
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
            enter = new Button();
            output = new TextBox();
            input = new TextBox();
            delete = new Button();
            SuspendLayout();
            // 
            // enter
            // 
            enter.Location = new Point(542, 178);
            enter.Name = "enter";
            enter.Size = new Size(94, 29);
            enter.TabIndex = 0;
            enter.Text = "submit";
            enter.UseVisualStyleBackColor = true;
            enter.Click += enter_Click;
            // 
            // output
            // 
            output.Location = new Point(167, 228);
            output.Name = "output";
            output.Size = new Size(361, 27);
            output.TabIndex = 1;
            // 
            // input
            // 
            input.Location = new Point(172, 178);
            input.Name = "input";
            input.Size = new Size(356, 27);
            input.TabIndex = 2;
            // 
            // delete
            // 
            delete.Location = new Point(542, 228);
            delete.Name = "delete";
            delete.Size = new Size(94, 29);
            delete.TabIndex = 3;
            delete.Text = "Clear";
            delete.UseVisualStyleBackColor = true;
            delete.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(757, 499);
            Controls.Add(delete);
            Controls.Add(input);
            Controls.Add(output);
            Controls.Add(enter);
            ImeMode = ImeMode.Off;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button enter;
        private TextBox output;
        private TextBox input;
        private Button delete;
    }
}
