namespace prjChalimondTriatlon
{
    partial class frmTriatlon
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTriatlon));
            dgvParticipantes = new DataGridView();
            numero = new DataGridViewTextBoxColumn();
            nombre = new DataGridViewTextBoxColumn();
            Pais = new DataGridViewTextBoxColumn();
            dgvPosiciones = new DataGridView();
            prueba = new DataGridViewTextBoxColumn();
            Participante1 = new DataGridViewTextBoxColumn();
            Participante2 = new DataGridViewTextBoxColumn();
            Participante3 = new DataGridViewTextBoxColumn();
            Participante4 = new DataGridViewTextBoxColumn();
            Participante5 = new DataGridViewTextBoxColumn();
            Participante6 = new DataGridViewTextBoxColumn();
            dgvGanadores = new DataGridView();
            puesto = new DataGridViewTextBoxColumn();
            NombreGanador = new DataGridViewTextBoxColumn();
            PaisGanador = new DataGridViewTextBoxColumn();
            PuntosGanador = new DataGridViewTextBoxColumn();
            btnAsignarParticipantes = new Button();
            btnDeterminarGanadores = new Button();
            btnSalir = new Button();
            picGanadores = new PictureBox();
            lblParticipante = new Label();
            lblPosiciones = new Label();
            lblGanadores = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvParticipantes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPosiciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGanadores).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picGanadores).BeginInit();
            SuspendLayout();
            // 
            // dgvParticipantes
            // 
            dgvParticipantes.AllowUserToAddRows = false;
            dgvParticipantes.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.Silver;
            dgvParticipantes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvParticipantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParticipantes.Columns.AddRange(new DataGridViewColumn[] { numero, nombre, Pais });
            dgvParticipantes.Location = new Point(12, 31);
            dgvParticipantes.Name = "dgvParticipantes";
            dgvParticipantes.Size = new Size(612, 155);
            dgvParticipantes.TabIndex = 0;
            dgvParticipantes.CellContentClick += dgvParticipantes_CellContentClick;
            // 
            // numero
            // 
            numero.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            numero.HeaderText = "Numero";
            numero.Name = "numero";
            // 
            // nombre
            // 
            nombre.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            nombre.HeaderText = "Nombre";
            nombre.Name = "nombre";
            // 
            // Pais
            // 
            Pais.HeaderText = "Pais";
            Pais.Name = "Pais";
            // 
            // dgvPosiciones
            // 
            dgvPosiciones.AllowUserToAddRows = false;
            dgvPosiciones.AllowUserToDeleteRows = false;
            dgvPosiciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPosiciones.Columns.AddRange(new DataGridViewColumn[] { prueba, Participante1, Participante2, Participante3, Participante4, Participante5, Participante6 });
            dgvPosiciones.Location = new Point(12, 227);
            dgvPosiciones.Name = "dgvPosiciones";
            dgvPosiciones.Size = new Size(775, 101);
            dgvPosiciones.TabIndex = 1;
            dgvPosiciones.CellContentClick += dgvPosiciones_CellContentClick;
            // 
            // prueba
            // 
            prueba.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            prueba.HeaderText = "Prueba";
            prueba.Name = "prueba";
            // 
            // Participante1
            // 
            Participante1.HeaderText = "Participante 1";
            Participante1.Name = "Participante1";
            // 
            // Participante2
            // 
            Participante2.HeaderText = "Participante 2";
            Participante2.Name = "Participante2";
            // 
            // Participante3
            // 
            Participante3.HeaderText = "Participante 3";
            Participante3.Name = "Participante3";
            // 
            // Participante4
            // 
            Participante4.HeaderText = "Participante 4";
            Participante4.Name = "Participante4";
            // 
            // Participante5
            // 
            Participante5.HeaderText = "Participante 5";
            Participante5.Name = "Participante5";
            // 
            // Participante6
            // 
            Participante6.HeaderText = "Participante 6";
            Participante6.Name = "Participante6";
            // 
            // dgvGanadores
            // 
            dgvGanadores.AllowUserToAddRows = false;
            dgvGanadores.AllowUserToDeleteRows = false;
            dgvGanadores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGanadores.Columns.AddRange(new DataGridViewColumn[] { puesto, NombreGanador, PaisGanador, PuntosGanador });
            dgvGanadores.Location = new Point(12, 405);
            dgvGanadores.Name = "dgvGanadores";
            dgvGanadores.ReadOnly = true;
            dgvGanadores.Size = new Size(531, 87);
            dgvGanadores.TabIndex = 2;
            // 
            // puesto
            // 
            puesto.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            puesto.HeaderText = "Puesto";
            puesto.Name = "puesto";
            puesto.ReadOnly = true;
            // 
            // NombreGanador
            // 
            NombreGanador.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            NombreGanador.HeaderText = "Nombre";
            NombreGanador.Name = "NombreGanador";
            NombreGanador.ReadOnly = true;
            // 
            // PaisGanador
            // 
            PaisGanador.HeaderText = "Pais";
            PaisGanador.Name = "PaisGanador";
            PaisGanador.ReadOnly = true;
            // 
            // PuntosGanador
            // 
            PuntosGanador.HeaderText = "Puntos";
            PuntosGanador.Name = "PuntosGanador";
            PuntosGanador.ReadOnly = true;
            // 
            // btnAsignarParticipantes
            // 
            btnAsignarParticipantes.Location = new Point(654, 27);
            btnAsignarParticipantes.Name = "btnAsignarParticipantes";
            btnAsignarParticipantes.Size = new Size(133, 49);
            btnAsignarParticipantes.TabIndex = 3;
            btnAsignarParticipantes.Text = "Asignar participantes";
            btnAsignarParticipantes.UseVisualStyleBackColor = true;
            btnAsignarParticipantes.Click += btnAsignarParticipantes_Click;
            // 
            // btnDeterminarGanadores
            // 
            btnDeterminarGanadores.Location = new Point(654, 82);
            btnDeterminarGanadores.Name = "btnDeterminarGanadores";
            btnDeterminarGanadores.Size = new Size(133, 49);
            btnDeterminarGanadores.TabIndex = 4;
            btnDeterminarGanadores.Text = "Ver ganadores";
            btnDeterminarGanadores.UseVisualStyleBackColor = true;
            btnDeterminarGanadores.Click += btnDeterminarGanadores_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(654, 137);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(133, 49);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // picGanadores
            // 
            picGanadores.Image = (Image)resources.GetObject("picGanadores.Image");
            picGanadores.Location = new Point(552, 347);
            picGanadores.Name = "picGanadores";
            picGanadores.Size = new Size(238, 156);
            picGanadores.SizeMode = PictureBoxSizeMode.StretchImage;
            picGanadores.TabIndex = 6;
            picGanadores.TabStop = false;
            // 
            // lblParticipante
            // 
            lblParticipante.AutoSize = true;
            lblParticipante.Location = new Point(21, 15);
            lblParticipante.Name = "lblParticipante";
            lblParticipante.Size = new Size(75, 15);
            lblParticipante.TabIndex = 7;
            lblParticipante.Text = "Participantes";
            // 
            // lblPosiciones
            // 
            lblPosiciones.AutoSize = true;
            lblPosiciones.Location = new Point(21, 209);
            lblPosiciones.Name = "lblPosiciones";
            lblPosiciones.Size = new Size(63, 15);
            lblPosiciones.TabIndex = 8;
            lblPosiciones.Text = "Posiciones";
            // 
            // lblGanadores
            // 
            lblGanadores.AutoSize = true;
            lblGanadores.Location = new Point(21, 387);
            lblGanadores.Name = "lblGanadores";
            lblGanadores.Size = new Size(63, 15);
            lblGanadores.TabIndex = 9;
            lblGanadores.Text = "Ganadores";
            // 
            // frmTriatlon
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 515);
            Controls.Add(lblGanadores);
            Controls.Add(lblPosiciones);
            Controls.Add(lblParticipante);
            Controls.Add(picGanadores);
            Controls.Add(btnSalir);
            Controls.Add(btnDeterminarGanadores);
            Controls.Add(btnAsignarParticipantes);
            Controls.Add(dgvGanadores);
            Controls.Add(dgvPosiciones);
            Controls.Add(dgvParticipantes);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmTriatlon";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Triatlon";
            Load += frmTriatlon_Load;
            ((System.ComponentModel.ISupportInitialize)dgvParticipantes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPosiciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGanadores).EndInit();
            ((System.ComponentModel.ISupportInitialize)picGanadores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvParticipantes;
        private DataGridView dgvPosiciones;
        private DataGridView dgvGanadores;
        private Button btnAsignarParticipantes;
        private Button btnDeterminarGanadores;
        private Button btnSalir;
        private PictureBox picGanadores;
        private DataGridViewTextBoxColumn prueba;
        private DataGridViewTextBoxColumn Participante1;
        private DataGridViewTextBoxColumn Participante2;
        private DataGridViewTextBoxColumn Participante3;
        private DataGridViewTextBoxColumn Participante4;
        private DataGridViewTextBoxColumn Participante5;
        private DataGridViewTextBoxColumn Participante6;
        private DataGridViewTextBoxColumn numero;
        private DataGridViewTextBoxColumn nombre;
        private DataGridViewTextBoxColumn Pais;
        private DataGridViewTextBoxColumn puesto;
        private DataGridViewTextBoxColumn NombreGanador;
        private DataGridViewTextBoxColumn PaisGanador;
        private DataGridViewTextBoxColumn PuntosGanador;
        private Label lblParticipante;
        private Label lblPosiciones;
        private Label lblGanadores;
    }
}
