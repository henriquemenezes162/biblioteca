namespace biblioteca
{
    partial class cadastro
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txttitulo = new TextBox();
            txtautor = new TextBox();
            txtgenero = new TextBox();
            label6 = new Label();
            txtano = new TextBox();
            btnsalvar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(248, 27);
            label1.Name = "label1";
            label1.Size = new Size(217, 32);
            label1.TabIndex = 0;
            label1.Text = "Cadastro De Livro";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(117, 95);
            label2.Name = "label2";
            label2.Size = new Size(113, 20);
            label2.TabIndex = 1;
            label2.Text = "Titulo Do Livro";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(113, 144);
            label3.Name = "label3";
            label3.Size = new Size(113, 20);
            label3.TabIndex = 2;
            label3.Text = "Autor Do Livro";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(113, 253);
            label4.Name = "label4";
            label4.Size = new Size(117, 20);
            label4.TabIndex = 3;
            label4.Text = "Genero do livro";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(145, 238);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 4;
            // 
            // txttitulo
            // 
            txttitulo.Location = new Point(236, 96);
            txttitulo.Name = "txttitulo";
            txttitulo.Size = new Size(255, 23);
            txttitulo.TabIndex = 5;
            // 
            // txtautor
            // 
            txtautor.Location = new Point(236, 145);
            txtautor.Name = "txtautor";
            txtautor.Size = new Size(255, 23);
            txtautor.TabIndex = 6;
            // 
            // txtgenero
            // 
            txtgenero.Location = new Point(236, 249);
            txtgenero.Name = "txtgenero";
            txtgenero.Size = new Size(255, 23);
            txtgenero.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(103, 203);
            label6.Name = "label6";
            label6.Size = new Size(139, 20);
            label6.TabIndex = 8;
            label6.Text = "Ano Da Publicação";
            // 
            // txtano
            // 
            txtano.Location = new Point(248, 204);
            txtano.Name = "txtano";
            txtano.Size = new Size(243, 23);
            txtano.TabIndex = 9;
            // 
            // btnsalvar
            // 
            btnsalvar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsalvar.Location = new Point(220, 363);
            btnsalvar.Name = "btnsalvar";
            btnsalvar.Size = new Size(334, 44);
            btnsalvar.TabIndex = 10;
            btnsalvar.Text = "Salvar Informações";
            btnsalvar.UseVisualStyleBackColor = true;
            btnsalvar.Click += btnsalvar_Click;
            // 
            // cadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnsalvar);
            Controls.Add(txtano);
            Controls.Add(label6);
            Controls.Add(txtgenero);
            Controls.Add(txtautor);
            Controls.Add(txttitulo);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "cadastro";
            Text = "cadastro";
            Load += cadastro_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txttitulo;
        private TextBox txtautor;
        private TextBox txtgenero;
        private Label label6;
        private TextBox txtano;
        private Button btnsalvar;
    }
}