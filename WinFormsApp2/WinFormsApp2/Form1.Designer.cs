namespace WinFormsApp2
{
    partial class Form1
    {


        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            chkMonitor = new CheckBox();
            chkTeclado = new CheckBox();
            chkMouse = new CheckBox();
            chkAuriculares = new CheckBox();
            chkNotebook = new CheckBox();
            lblTotal = new Label();
            btnCalcular = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();

            groupBox1.BackColor = Color.LightSkyBlue;
            groupBox1.Controls.Add(chkMonitor);
            groupBox1.Controls.Add(chkTeclado);
            groupBox1.Controls.Add(chkMouse);
            groupBox1.Controls.Add(chkAuriculares);
            groupBox1.Controls.Add(chkNotebook);
            groupBox1.Location = new Point(20, 20);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(320, 180);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Electrónica";

            chkMonitor.AutoSize = true;
            chkMonitor.Location = new Point(20, 130);
            chkMonitor.Name = "chkMonitor";
            chkMonitor.Size = new Size(129, 19);
            chkMonitor.TabIndex = 4;
            chkMonitor.Text = "Monitor --> $80000";
            chkMonitor.UseVisualStyleBackColor = true;
        
            chkTeclado.AutoSize = true;
            chkTeclado.Location = new Point(20, 105);
            chkTeclado.Name = "chkTeclado";
            chkTeclado.Size = new Size(126, 19);
            chkTeclado.TabIndex = 3;
            chkTeclado.Text = "Teclado --> $15000";
            chkTeclado.UseVisualStyleBackColor = true;

            chkMouse.AutoSize = true;
            chkMouse.Location = new Point(20, 80);
            chkMouse.Name = "chkMouse";
            chkMouse.Size = new Size(122, 19);
            chkMouse.TabIndex = 2;
            chkMouse.Text = "Mouse --> $10000";
            chkMouse.UseVisualStyleBackColor = true;
 
            chkAuriculares.AutoSize = true;
            chkAuriculares.Location = new Point(20, 55);
            chkAuriculares.Name = "chkAuriculares";
            chkAuriculares.Size = new Size(145, 19);
            chkAuriculares.TabIndex = 1;
            chkAuriculares.Text = "Auriculares --> $20000";
            chkAuriculares.UseVisualStyleBackColor = true;

            chkNotebook.AutoSize = true;
            chkNotebook.Location = new Point(20, 30);
            chkNotebook.Name = "chkNotebook";
            chkNotebook.Size = new Size(145, 19);
            chkNotebook.TabIndex = 0;
            chkNotebook.Text = "Notebook --> $250000";
            chkNotebook.UseVisualStyleBackColor = true;
    
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Location = new Point(20, 220);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(50, 19);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "TOTAL";

            btnCalcular.BackColor = Color.LightGreen;
            btnCalcular.Location = new Point(240, 215);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(100, 35);
            btnCalcular.TabIndex = 2;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;

            ClientSize = new Size(370, 270);
            Controls.Add(btnCalcular);
            Controls.Add(lblTotal);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Tienda Electrónica";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }



        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkNotebook;
        private System.Windows.Forms.CheckBox chkAuriculares;
        private System.Windows.Forms.CheckBox chkMouse;
        private System.Windows.Forms.CheckBox chkTeclado;
        private System.Windows.Forms.CheckBox chkMonitor;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnCalcular;
    }
}
      
