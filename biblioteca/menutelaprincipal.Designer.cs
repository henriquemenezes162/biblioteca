namespace biblioteca
{
    partial class menutelaprincipal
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
            dgvlivros = new DataGridView();
            btnnovo = new Button();
            btneditar = new Button();
            btnexcluir = new Button();
            btnsair = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvlivros).BeginInit();
            SuspendLayout();
            // 
            // dgvlivros
            // 
            dgvlivros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvlivros.Location = new Point(87, 24);
            dgvlivros.Name = "dgvlivros";
            dgvlivros.Size = new Size(675, 223);
            dgvlivros.TabIndex = 0;
            // 
            // btnnovo
            // 
            btnnovo.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnnovo.Location = new Point(87, 308);
            btnnovo.Name = "btnnovo";
            btnnovo.Size = new Size(131, 42);
            btnnovo.TabIndex = 1;
            btnnovo.Text = "novo";
            btnnovo.UseVisualStyleBackColor = true;
            btnnovo.Click += btnnovo_Click;
            // 
            // btneditar
            // 
            btneditar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btneditar.Location = new Point(273, 308);
            btneditar.Name = "btneditar";
            btneditar.Size = new Size(131, 42);
            btneditar.TabIndex = 2;
            btneditar.Text = "editar";
            btneditar.UseVisualStyleBackColor = true;
            btneditar.Click += btneditar_Click;
            // 
            // btnexcluir
            // 
            btnexcluir.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnexcluir.Location = new Point(456, 308);
            btnexcluir.Name = "btnexcluir";
            btnexcluir.Size = new Size(131, 42);
            btnexcluir.TabIndex = 3;
            btnexcluir.Text = "excluir";
            btnexcluir.UseVisualStyleBackColor = true;
            btnexcluir.Click += btnexcluir_Click;
            // 
            // btnsair
            // 
            btnsair.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsair.Location = new Point(631, 308);
            btnsair.Name = "btnsair";
            btnsair.Size = new Size(131, 42);
            btnsair.TabIndex = 4;
            btnsair.Text = "sair";
            btnsair.UseVisualStyleBackColor = true;
            btnsair.Click += btnsair_Click;
            // 
            // menutelaprincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnsair);
            Controls.Add(btnexcluir);
            Controls.Add(btneditar);
            Controls.Add(btnnovo);
            Controls.Add(dgvlivros);
            Name = "menutelaprincipal";
            Text = "Form1";
            Load += menutelaprincipal_Load;
            ((System.ComponentModel.ISupportInitialize)dgvlivros).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvlivros;
        private Button btnnovo;
        private Button btneditar;
        private Button btnexcluir;
        private Button btnsair;
    }
}
