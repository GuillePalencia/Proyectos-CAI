namespace GestionDeCapacitacionesCorporativas
{
    partial class FrmMenuPrincipal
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
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnCertifHist = new System.Windows.Forms.Button();
            this.btnAsistenciaCalif = new System.Windows.Forms.Button();
            this.btnInscripcion = new System.Windows.Forms.Button();
            this.btnGestionCursos = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.flowLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.AutoSize = true;
            this.flowLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLayoutPanel1.Controls.Add(this.btnGestionCursos);
            this.flowLayoutPanel1.Controls.Add(this.btnInscripcion);
            this.flowLayoutPanel1.Controls.Add(this.btnAsistenciaCalif);
            this.flowLayoutPanel1.Controls.Add(this.btnCertifHist);
            this.flowLayoutPanel1.Controls.Add(this.btnSalir);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(65, 39);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(183, 160);
            this.flowLayoutPanel1.TabIndex = 0;
            this.flowLayoutPanel1.WrapContents = false;
            // 
            // btnSalir
            // 
            this.btnSalir.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSalir.Location = new System.Drawing.Point(3, 131);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(177, 26);
            this.btnSalir.TabIndex = 7;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnCertifHist
            // 
            this.btnCertifHist.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCertifHist.Location = new System.Drawing.Point(3, 99);
            this.btnCertifHist.Name = "btnCertifHist";
            this.btnCertifHist.Size = new System.Drawing.Size(177, 26);
            this.btnCertifHist.TabIndex = 8;
            this.btnCertifHist.Text = "Certificados e Historial";
            this.btnCertifHist.UseVisualStyleBackColor = true;
            // 
            // btnAsistenciaCalif
            // 
            this.btnAsistenciaCalif.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAsistenciaCalif.Location = new System.Drawing.Point(3, 67);
            this.btnAsistenciaCalif.Name = "btnAsistenciaCalif";
            this.btnAsistenciaCalif.Size = new System.Drawing.Size(177, 26);
            this.btnAsistenciaCalif.TabIndex = 6;
            this.btnAsistenciaCalif.Text = "Asistencia y Calificaciones";
            this.btnAsistenciaCalif.UseVisualStyleBackColor = true;
            // 
            // btnInscripcion
            // 
            this.btnInscripcion.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnInscripcion.Location = new System.Drawing.Point(3, 35);
            this.btnInscripcion.Name = "btnInscripcion";
            this.btnInscripcion.Size = new System.Drawing.Size(177, 26);
            this.btnInscripcion.TabIndex = 5;
            this.btnInscripcion.Text = "Inscrpción a Cursos";
            this.btnInscripcion.UseVisualStyleBackColor = true;
            // 
            // btnGestionCursos
            // 
            this.btnGestionCursos.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGestionCursos.Location = new System.Drawing.Point(3, 3);
            this.btnGestionCursos.Name = "btnGestionCursos";
            this.btnGestionCursos.Size = new System.Drawing.Size(177, 26);
            this.btnGestionCursos.TabIndex = 0;
            this.btnGestionCursos.Text = "Gestión de Cursos";
            this.btnGestionCursos.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.flowLayoutPanel1);
            this.groupBox1.Location = new System.Drawing.Point(223, 85);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(314, 233);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Menu Principal";
            // 
            // FrmMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmMenuPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menú principal – Talentum S.A.";
            this.flowLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnGestionCursos;
        private System.Windows.Forms.Button btnInscripcion;
        private System.Windows.Forms.Button btnAsistenciaCalif;
        private System.Windows.Forms.Button btnCertifHist;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}