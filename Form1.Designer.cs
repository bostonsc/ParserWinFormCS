namespace RemoveTextWinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnOpenFile;
        private Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnOpenFile = new Button();
            lblStatus = new Label();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // btnOpenFile
            // 
            btnOpenFile.Location = new Point(30, 30);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.Size = new Size(150, 40);
            btnOpenFile.TabIndex = 0;
            btnOpenFile.Text = "Open PCF File";
            btnOpenFile.UseVisualStyleBackColor = true;
            btnOpenFile.Click += btnOpenFile_Click;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(30, 90);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(484, 84);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Status: Waiting for file...";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(30, 177);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Both;
            textBox1.Size = new Size(484, 261);
            textBox1.TabIndex = 2;
            // 
            // Form1
            // 
            ClientSize = new Size(526, 459);
            Controls.Add(textBox1);
            Controls.Add(btnOpenFile);
            Controls.Add(lblStatus);
            Name = "Form1";
            Text = "BOM_Plant3D_ Remover";
            ResumeLayout(false);
            PerformLayout();
        }
        private TextBox textBox1;
    }
}