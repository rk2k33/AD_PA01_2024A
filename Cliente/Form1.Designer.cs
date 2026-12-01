namespace Cliente
{
    partial class FrmValidador
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.pnlPlaca = new System.Windows.Forms.Panel();
            this.cbxSabado = new System.Windows.Forms.CheckBox();
            this.cbxViernes = new System.Windows.Forms.CheckBox();
            this.cbxJueves = new System.Windows.Forms.CheckBox();
            this.cbxMiercoles = new System.Windows.Forms.CheckBox();
            this.cbxMartes = new System.Windows.Forms.CheckBox();
            this.cbxDomingo = new System.Windows.Forms.CheckBox();
            this.cbxLunes = new System.Windows.Forms.CheckBox();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.lblPlaca = new System.Windows.Forms.Label();
            this.btnNumConsultas = new System.Windows.Forms.Button();
            this.txtPlaca = new System.Windows.Forms.TextBox();
            this.lblModelo = new System.Windows.Forms.Label();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.pnlLogin.SuspendLayout();
            this.pnlPlaca.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLogin
            // 
            this.pnlLogin.Controls.Add(this.lblPassword);
            this.pnlLogin.Controls.Add(this.lblUsuario);
            this.pnlLogin.Controls.Add(this.btnIniciar);
            this.pnlLogin.Controls.Add(this.txtPassword);
            this.pnlLogin.Controls.Add(this.txtUsuario);
            this.pnlLogin.Location = new System.Drawing.Point(12, 10);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new System.Drawing.Size(483, 66);
            this.pnlLogin.TabIndex = 6;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(17, 37);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(64, 13);
            this.lblPassword.TabIndex = 9;
            this.lblPassword.Text = "Contraseña:";
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(17, 15);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(99, 13);
            this.lblUsuario.TabIndex = 8;
            this.lblUsuario.Text = "Nombre de usuario:";
            // 
            // btnIniciar
            // 
            this.btnIniciar.Location = new System.Drawing.Point(339, 32);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(105, 23);
            this.btnIniciar.TabIndex = 7;
            this.btnIniciar.Text = "Iniciar";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(146, 37);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(152, 20);
            this.txtPassword.TabIndex = 6;
            this.txtPassword.Text = "admin20";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Location = new System.Drawing.Point(146, 8);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(152, 20);
            this.txtUsuario.TabIndex = 5;
            this.txtUsuario.Text = "root";
            // 
            // pnlPlaca
            // 
            this.pnlPlaca.Controls.Add(this.lblMarca);
            this.pnlPlaca.Controls.Add(this.txtMarca);
            this.pnlPlaca.Controls.Add(this.lblModelo);
            this.pnlPlaca.Controls.Add(this.txtModelo);
            this.pnlPlaca.Controls.Add(this.cbxSabado);
            this.pnlPlaca.Controls.Add(this.cbxViernes);
            this.pnlPlaca.Controls.Add(this.cbxJueves);
            this.pnlPlaca.Controls.Add(this.cbxMiercoles);
            this.pnlPlaca.Controls.Add(this.cbxMartes);
            this.pnlPlaca.Controls.Add(this.cbxDomingo);
            this.pnlPlaca.Controls.Add(this.cbxLunes);
            this.pnlPlaca.Controls.Add(this.btnConsultar);
            this.pnlPlaca.Controls.Add(this.lblPlaca);
            this.pnlPlaca.Controls.Add(this.btnNumConsultas);
            this.pnlPlaca.Controls.Add(this.txtPlaca);
            this.pnlPlaca.Location = new System.Drawing.Point(15, 96);
            this.pnlPlaca.Name = "pnlPlaca";
            this.pnlPlaca.Size = new System.Drawing.Size(480, 153);
            this.pnlPlaca.TabIndex = 8;
            // 
            // cbxSabado
            // 
            this.cbxSabado.AutoSize = true;
            this.cbxSabado.Location = new System.Drawing.Point(394, 83);
            this.cbxSabado.Name = "cbxSabado";
            this.cbxSabado.Size = new System.Drawing.Size(63, 17);
            this.cbxSabado.TabIndex = 18;
            this.cbxSabado.Text = "Sábado";
            this.cbxSabado.UseVisualStyleBackColor = true;
            // 
            // cbxViernes
            // 
            this.cbxViernes.AutoSize = true;
            this.cbxViernes.Location = new System.Drawing.Point(336, 83);
            this.cbxViernes.Name = "cbxViernes";
            this.cbxViernes.Size = new System.Drawing.Size(61, 17);
            this.cbxViernes.TabIndex = 17;
            this.cbxViernes.Text = "Viernes";
            this.cbxViernes.UseVisualStyleBackColor = true;
            // 
            // cbxJueves
            // 
            this.cbxJueves.AutoSize = true;
            this.cbxJueves.Location = new System.Drawing.Point(280, 83);
            this.cbxJueves.Name = "cbxJueves";
            this.cbxJueves.Size = new System.Drawing.Size(60, 17);
            this.cbxJueves.TabIndex = 16;
            this.cbxJueves.Text = "Jueves";
            this.cbxJueves.UseVisualStyleBackColor = true;
            // 
            // cbxMiercoles
            // 
            this.cbxMiercoles.AutoSize = true;
            this.cbxMiercoles.Location = new System.Drawing.Point(211, 83);
            this.cbxMiercoles.Name = "cbxMiercoles";
            this.cbxMiercoles.Size = new System.Drawing.Size(71, 17);
            this.cbxMiercoles.TabIndex = 15;
            this.cbxMiercoles.Text = "Miércoles";
            this.cbxMiercoles.UseVisualStyleBackColor = true;
            // 
            // cbxMartes
            // 
            this.cbxMartes.AutoSize = true;
            this.cbxMartes.Location = new System.Drawing.Point(151, 83);
            this.cbxMartes.Name = "cbxMartes";
            this.cbxMartes.Size = new System.Drawing.Size(58, 17);
            this.cbxMartes.TabIndex = 14;
            this.cbxMartes.Text = "Martes";
            this.cbxMartes.UseVisualStyleBackColor = true;
            // 
            // cbxDomingo
            // 
            this.cbxDomingo.AutoSize = true;
            this.cbxDomingo.Location = new System.Drawing.Point(23, 83);
            this.cbxDomingo.Name = "cbxDomingo";
            this.cbxDomingo.Size = new System.Drawing.Size(68, 17);
            this.cbxDomingo.TabIndex = 13;
            this.cbxDomingo.Text = "Domingo";
            this.cbxDomingo.UseVisualStyleBackColor = true;
            // 
            // cbxLunes
            // 
            this.cbxLunes.AutoSize = true;
            this.cbxLunes.Location = new System.Drawing.Point(91, 83);
            this.cbxLunes.Name = "cbxLunes";
            this.cbxLunes.Size = new System.Drawing.Size(55, 17);
            this.cbxLunes.TabIndex = 12;
            this.cbxLunes.Text = "Lunes";
            this.cbxLunes.UseVisualStyleBackColor = true;
            // 
            // btnConsultar
            // 
            this.btnConsultar.Location = new System.Drawing.Point(336, 44);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(105, 23);
            this.btnConsultar.TabIndex = 11;
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.UseVisualStyleBackColor = true;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            // 
            // lblPlaca
            // 
            this.lblPlaca.AutoSize = true;
            this.lblPlaca.Location = new System.Drawing.Point(14, 47);
            this.lblPlaca.Name = "lblPlaca";
            this.lblPlaca.Size = new System.Drawing.Size(37, 13);
            this.lblPlaca.TabIndex = 10;
            this.lblPlaca.Text = "Placa:";
            // 
            // btnNumConsultas
            // 
            this.btnNumConsultas.Location = new System.Drawing.Point(170, 117);
            this.btnNumConsultas.Name = "btnNumConsultas";
            this.btnNumConsultas.Size = new System.Drawing.Size(170, 23);
            this.btnNumConsultas.TabIndex = 9;
            this.btnNumConsultas.Text = "Número de consultas";
            this.btnNumConsultas.UseVisualStyleBackColor = true;
            this.btnNumConsultas.Click += new System.EventHandler(this.btnNumConsultas_Click);
            // 
            // txtPlaca
            // 
            this.txtPlaca.Location = new System.Drawing.Point(108, 44);
            this.txtPlaca.Name = "txtPlaca";
            this.txtPlaca.Size = new System.Drawing.Size(135, 20);
            this.txtPlaca.TabIndex = 8;
            // 
            // lblModelo
            // 
            this.lblModelo.AutoSize = true;
            this.lblModelo.Location = new System.Drawing.Point(14, 15);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(45, 13);
            this.lblModelo.TabIndex = 20;
            this.lblModelo.Text = "Modelo:";
            // 
            // txtModelo
            // 
            this.txtModelo.Location = new System.Drawing.Point(108, 12);
            this.txtModelo.Name = "txtModelo";
            this.txtModelo.Size = new System.Drawing.Size(135, 20);
            this.txtModelo.TabIndex = 19;
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(251, 18);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(40, 13);
            this.lblMarca.TabIndex = 22;
            this.lblMarca.Text = "Marca:";
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(320, 15);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(137, 20);
            this.txtMarca.TabIndex = 21;
            // 
            // FrmValidador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(507, 258);
            this.Controls.Add(this.pnlPlaca);
            this.Controls.Add(this.pnlLogin);
            this.Name = "FrmValidador";
            this.Text = "Hoy no Circula";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmValidador_FormClosing);
            this.Load += new System.EventHandler(this.FrmValidador_Load);
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            this.pnlPlaca.ResumeLayout(false);
            this.pnlPlaca.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Panel pnlPlaca;
        private System.Windows.Forms.CheckBox cbxSabado;
        private System.Windows.Forms.CheckBox cbxViernes;
        private System.Windows.Forms.CheckBox cbxJueves;
        private System.Windows.Forms.CheckBox cbxMiercoles;
        private System.Windows.Forms.CheckBox cbxMartes;
        private System.Windows.Forms.CheckBox cbxDomingo;
        private System.Windows.Forms.CheckBox cbxLunes;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.Button btnNumConsultas;
        private System.Windows.Forms.TextBox txtPlaca;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.TextBox txtModelo;
    }
}
