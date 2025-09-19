namespace Agencia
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
            Grilla_Clientes = new DataGridView();
            Grilla_Viajes = new DataGridView();
            Grilla_Reservas = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)Grilla_Clientes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Grilla_Viajes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Grilla_Reservas).BeginInit();
            SuspendLayout();
            // 
            // Grilla_Clientes
            // 
            Grilla_Clientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Grilla_Clientes.Location = new Point(41, 27);
            Grilla_Clientes.Name = "Grilla_Clientes";
            Grilla_Clientes.Size = new Size(240, 150);
            Grilla_Clientes.TabIndex = 0;
            // 
            // Grilla_Viajes
            // 
            Grilla_Viajes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Grilla_Viajes.Location = new Point(446, 31);
            Grilla_Viajes.Name = "Grilla_Viajes";
            Grilla_Viajes.Size = new Size(240, 150);
            Grilla_Viajes.TabIndex = 1;
            // 
            // Grilla_Reservas
            // 
            Grilla_Reservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Grilla_Reservas.Location = new Point(41, 216);
            Grilla_Reservas.Name = "Grilla_Reservas";
            Grilla_Reservas.Size = new Size(240, 150);
            Grilla_Reservas.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(126, 9);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 3;
            label1.Text = "Clientes";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(546, 13);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 4;
            label2.Text = "Viajes";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(126, 198);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 5;
            label3.Text = "Reservas";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(731, 396);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Grilla_Reservas);
            Controls.Add(Grilla_Viajes);
            Controls.Add(Grilla_Clientes);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)Grilla_Clientes).EndInit();
            ((System.ComponentModel.ISupportInitialize)Grilla_Viajes).EndInit();
            ((System.ComponentModel.ISupportInitialize)Grilla_Reservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView Grilla_Clientes;
        private DataGridView Grilla_Viajes;
        private DataGridView Grilla_Reservas;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
