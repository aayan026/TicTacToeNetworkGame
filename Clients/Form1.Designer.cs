namespace Clients
{
    partial class Form1 : System.Windows.Forms.Form // Ensure Form1 inherits from System.Windows.Forms.Form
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
            bttn00 = new Button();
            bttn01 = new Button();
            bttn02 = new Button();
            bttn10 = new Button();
            bttn11 = new Button();
            bttn12 = new Button();
            bttn20 = new Button();
            bttn21 = new Button();
            bttn22 = new Button();
            SuspendLayout();
            // 
            // bttn00
            // 
            bttn00.Location = new Point(12, 12);
            bttn00.Name = "bttn00";
            bttn00.Size = new Size(128, 118);
            bttn00.TabIndex = 0;
            bttn00.UseVisualStyleBackColor = true;
            // 
            // bttn01
            // 
            bttn01.Location = new Point(146, 12);
            bttn01.Name = "bttn01";
            bttn01.Size = new Size(128, 118);
            bttn01.TabIndex = 1;
            bttn01.UseVisualStyleBackColor = true;
            // 
            // bttn02
            // 
            bttn02.Location = new Point(280, 12);
            bttn02.Name = "bttn02";
            bttn02.Size = new Size(128, 118);
            bttn02.TabIndex = 2;
            bttn02.UseVisualStyleBackColor = true;
            // 
            // bttn10
            // 
            bttn10.Location = new Point(12, 136);
            bttn10.Name = "bttn10";
            bttn10.Size = new Size(128, 118);
            bttn10.TabIndex = 3;
            bttn10.UseVisualStyleBackColor = true;
            // 
            // bttn11
            // 
            bttn11.Location = new Point(146, 136);
            bttn11.Name = "bttn11";
            bttn11.Size = new Size(128, 118);
            bttn11.TabIndex = 4;
            bttn11.UseVisualStyleBackColor = true;
            // 
            // bttn12
            // 
            bttn12.Location = new Point(280, 136);
            bttn12.Name = "bttn12";
            bttn12.Size = new Size(128, 118);
            bttn12.TabIndex = 5;
            bttn12.UseVisualStyleBackColor = true;
            // 
            // bttn20
            // 
            bttn20.Location = new Point(12, 260);
            bttn20.Name = "bttn20";
            bttn20.Size = new Size(128, 118);
            bttn20.TabIndex = 6;
            bttn20.UseVisualStyleBackColor = true;
            // 
            // bttn21
            // 
            bttn21.Location = new Point(146, 260);
            bttn21.Name = "bttn21";
            bttn21.Size = new Size(128, 118);
            bttn21.TabIndex = 7;
            bttn21.UseVisualStyleBackColor = true;
            // 
            // bttn22
            // 
            bttn22.Location = new Point(280, 260);
            bttn22.Name = "bttn22";
            bttn22.Size = new Size(128, 118);
            bttn22.TabIndex = 8;
            bttn22.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(422, 390);
            Controls.Add(bttn22);
            Controls.Add(bttn21);
            Controls.Add(bttn20);
            Controls.Add(bttn12);
            Controls.Add(bttn11);
            Controls.Add(bttn10);
            Controls.Add(bttn02);
            Controls.Add(bttn01);
            Controls.Add(bttn00);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button bttn00;
        private Button bttn01;
        private Button bttn02;
        private Button bttn10;
        private Button bttn11;
        private Button bttn12;
        private Button bttn20;
        private Button bttn21;
        private Button bttn22;
    }
}
