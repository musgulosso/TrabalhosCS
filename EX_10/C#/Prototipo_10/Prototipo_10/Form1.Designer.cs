namespace Prototipo_10
{
    partial class Login
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.logarL = new System.Windows.Forms.Button();
            this.criarL = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.usuarioL = new System.Windows.Forms.Label();
            this.senhaL = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // logarL
            // 
            this.logarL.Location = new System.Drawing.Point(438, 295);
            this.logarL.Name = "logarL";
            this.logarL.Size = new System.Drawing.Size(115, 30);
            this.logarL.TabIndex = 0;
            this.logarL.Text = "Logar";
            this.logarL.UseVisualStyleBackColor = true;
            // 
            // criarL
            // 
            this.criarL.Location = new System.Drawing.Point(200, 298);
            this.criarL.Name = "criarL";
            this.criarL.Size = new System.Drawing.Size(171, 24);
            this.criarL.TabIndex = 1;
            this.criarL.Text = "Criar perfil";
            this.criarL.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(162, 114);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(340, 20);
            this.textBox1.TabIndex = 2;
            // 
            // usuarioL
            // 
            this.usuarioL.AutoSize = true;
            this.usuarioL.Location = new System.Drawing.Point(55, 114);
            this.usuarioL.Name = "usuarioL";
            this.usuarioL.Size = new System.Drawing.Size(46, 13);
            this.usuarioL.TabIndex = 4;
            this.usuarioL.Text = "Usuário:";
            // 
            // senhaL
            // 
            this.senhaL.AutoSize = true;
            this.senhaL.Location = new System.Drawing.Point(55, 159);
            this.senhaL.Name = "senhaL";
            this.senhaL.Size = new System.Drawing.Size(41, 13);
            this.senhaL.TabIndex = 5;
            this.senhaL.Text = "Senha:";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(162, 159);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(340, 20);
            this.textBox2.TabIndex = 6;
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(565, 337);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.senhaL);
            this.Controls.Add(this.usuarioL);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.criarL);
            this.Controls.Add(this.logarL);
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Login_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button logarL;
        private System.Windows.Forms.Button criarL;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label usuarioL;
        private System.Windows.Forms.Label senhaL;
        private System.Windows.Forms.TextBox textBox2;
    }
}

