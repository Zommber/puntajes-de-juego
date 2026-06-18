using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace puntajes_de_juego
{
    partial class Form1
    {
        private IContainer components = null;
        private TextBox txtPuntaje;
        private Button btnRegistrar;
        private ListBox lstPuntajes;
        private Label lblRecord;
        private Label lblInstrucciones;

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
            txtPuntaje = new TextBox();
            btnRegistrar = new Button();
            lstPuntajes = new ListBox();
            lblRecord = new Label();
            lblInstrucciones = new Label();
            lblRecordCaption = new Label();
            SuspendLayout();
            // 
            // txtPuntaje
            // 
            txtPuntaje.Location = new Point(20, 40);
            txtPuntaje.Name = "txtPuntaje";
            txtPuntaje.PlaceholderText = "Ej. 1500";
            txtPuntaje.Size = new Size(200, 27);
            txtPuntaje.TabIndex = 1;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(235, 38);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(100, 28);
            btnRegistrar.TabIndex = 2;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // lstPuntajes
            // 
            lstPuntajes.Location = new Point(20, 12);
            lstPuntajes.Name = "lstPuntajes";
            lstPuntajes.Size = new Size(315, 104);
            lstPuntajes.TabIndex = 3;
            lstPuntajes.SelectedIndexChanged += lstPuntajes_SelectedIndexChanged;
            // 
            // lblRecord
            // 
            lblRecord.AutoSize = true;
            lblRecord.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRecord.Location = new Point(80, 210);
            lblRecord.Name = "lblRecord";
            lblRecord.Size = new Size(39, 20);
            lblRecord.TabIndex = 5;
            lblRecord.Text = "N/A";
            // 
            // lblInstrucciones
            // 
            lblInstrucciones.AutoSize = true;
            lblInstrucciones.ForeColor = Color.DarkBlue;
            lblInstrucciones.Location = new Point(20, 12);
            lblInstrucciones.Name = "lblInstrucciones";
            lblInstrucciones.Size = new Size(374, 20);
            lblInstrucciones.TabIndex = 0;
            lblInstrucciones.Text = "Ingrese un puntaje entero (>= 0) y presione \"Registrar\".";
            // 
            // lblRecordCaption
            // 
            lblRecordCaption.AutoSize = true;
            lblRecordCaption.Location = new Point(20, 210);
            lblRecordCaption.Name = "lblRecordCaption";
            lblRecordCaption.Size = new Size(59, 20);
            lblRecordCaption.TabIndex = 4;
            lblRecordCaption.Text = "Récord:";
            // 
            // Form1
            // 
            AcceptButton = btnRegistrar;
            ClientSize = new Size(380, 260);
            Controls.Add(lblInstrucciones);
            Controls.Add(txtPuntaje);
            Controls.Add(btnRegistrar);
            Controls.Add(lstPuntajes);
            Controls.Add(lblRecordCaption);
            Controls.Add(lblRecord);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Control de Puntajes - Top 5";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblRecordCaption;
    }
}