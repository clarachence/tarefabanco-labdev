namespace BandoDeDadosLocal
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
            buttonCriarTabela = new Button();
            ExcluirTabela = new Button();
            InserirDados = new Button();
            SuspendLayout();
            // 
            // buttonCriarTabela
            // 
            buttonCriarTabela.Location = new Point(305, 57);
            buttonCriarTabela.Name = "buttonCriarTabela";
            buttonCriarTabela.Size = new Size(182, 49);
            buttonCriarTabela.TabIndex = 0;
            buttonCriarTabela.Text = "Criar Tabela";
            buttonCriarTabela.UseVisualStyleBackColor = true;
            buttonCriarTabela.Click += CriarTabela;
            // 
            // ExcluirTabela
            // 
            ExcluirTabela.Location = new Point(305, 112);
            ExcluirTabela.Name = "ExcluirTabela";
            ExcluirTabela.Size = new Size(182, 51);
            ExcluirTabela.TabIndex = 1;
            ExcluirTabela.Text = "Excluir Tabela";
            ExcluirTabela.UseVisualStyleBackColor = true;
            ExcluirTabela.Click += DeletarTabela;
            // 
            // InserirDados
            // 
            InserirDados.Location = new Point(305, 169);
            InserirDados.Name = "InserirDados";
            InserirDados.Size = new Size(182, 46);
            InserirDados.TabIndex = 2;
            InserirDados.Text = "Inserir Dados";
            InserirDados.UseVisualStyleBackColor = true;
            InserirDados.Click += this.InserirDados;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(InserirDados);
            Controls.Add(ExcluirTabela);
            Controls.Add(buttonCriarTabela);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonCriarTabela;
        private Button ExcluirTabela;
        private Button InserirDados;
    }
}
