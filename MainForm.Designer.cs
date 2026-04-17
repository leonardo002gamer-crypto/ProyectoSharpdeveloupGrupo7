/*
 * Creado por SharpDevelop.
 * Usuario: alfon
 * Fecha: 4/4/2026
 * Hora: 21:14
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace Proyecto12
{
	partial class txtContrasena
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(txtContrasena));
			this.lblNombre = new System.Windows.Forms.Label();
			this.txtNombre = new System.Windows.Forms.TextBox();
			this.lblContrasena = new System.Windows.Forms.Label();
			this.texContrasena = new System.Windows.Forms.TextBox();
			this.lblTitulo = new System.Windows.Forms.Label();
			this.lblEmail = new System.Windows.Forms.Label();
			this.txtEmail = new System.Windows.Forms.TextBox();
			this.lblConfirmar = new System.Windows.Forms.Label();
			this.txtConfirmar = new System.Windows.Forms.TextBox();
			this.lblRol = new System.Windows.Forms.Label();
			this.cmbRol = new System.Windows.Forms.ComboBox();
			this.btnRegistrar = new System.Windows.Forms.Button();
			this.btnLimpiar = new System.Windows.Forms.Button();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// lblNombre
			// 
			this.lblNombre.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNombre.Location = new System.Drawing.Point(65, 103);
			this.lblNombre.Name = "lblNombre";
			this.lblNombre.Size = new System.Drawing.Size(142, 31);
			this.lblNombre.TabIndex = 0;
			this.lblNombre.Text = "Nombre completo:";
			// 
			// txtNombre
			// 
			this.txtNombre.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtNombre.Location = new System.Drawing.Point(226, 103);
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(142, 33);
			this.txtNombre.TabIndex = 1;
			this.txtNombre.TextChanged += new System.EventHandler(this.TxtNombreTextChanged);
			// 
			// lblContrasena
			// 
			this.lblContrasena.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblContrasena.Location = new System.Drawing.Point(65, 183);
			this.lblContrasena.Name = "lblContrasena";
			this.lblContrasena.Size = new System.Drawing.Size(142, 31);
			this.lblContrasena.TabIndex = 2;
			this.lblContrasena.Text = "Contraseña:";
			// 
			// texContrasena
			// 
			this.texContrasena.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.texContrasena.Location = new System.Drawing.Point(226, 186);
			this.texContrasena.Name = "texContrasena";
			this.texContrasena.Size = new System.Drawing.Size(142, 33);
			this.texContrasena.TabIndex = 3;
			// 
			// lblTitulo
			// 
			this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitulo.Location = new System.Drawing.Point(344, 9);
			this.lblTitulo.Name = "lblTitulo";
			this.lblTitulo.Size = new System.Drawing.Size(446, 38);
			this.lblTitulo.TabIndex = 4;
			this.lblTitulo.Text = "REGISTRO DE USUARIO QUIZ";
			// 
			// lblEmail
			// 
			this.lblEmail.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblEmail.Location = new System.Drawing.Point(65, 139);
			this.lblEmail.Name = "lblEmail";
			this.lblEmail.Size = new System.Drawing.Size(142, 31);
			this.lblEmail.TabIndex = 5;
			this.lblEmail.Text = "Correo Electronico:";
			// 
			// txtEmail
			// 
			this.txtEmail.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtEmail.Location = new System.Drawing.Point(226, 142);
			this.txtEmail.Name = "txtEmail";
			this.txtEmail.Size = new System.Drawing.Size(142, 33);
			this.txtEmail.TabIndex = 6;
			// 
			// lblConfirmar
			// 
			this.lblConfirmar.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblConfirmar.Location = new System.Drawing.Point(65, 221);
			this.lblConfirmar.Name = "lblConfirmar";
			this.lblConfirmar.Size = new System.Drawing.Size(151, 31);
			this.lblConfirmar.TabIndex = 7;
			this.lblConfirmar.Text = "Confirmar contraseña:";
			// 
			// txtConfirmar
			// 
			this.txtConfirmar.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtConfirmar.Location = new System.Drawing.Point(226, 221);
			this.txtConfirmar.Name = "txtConfirmar";
			this.txtConfirmar.Size = new System.Drawing.Size(142, 33);
			this.txtConfirmar.TabIndex = 8;
			// 
			// lblRol
			// 
			this.lblRol.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblRol.Location = new System.Drawing.Point(65, 257);
			this.lblRol.Name = "lblRol";
			this.lblRol.Size = new System.Drawing.Size(131, 24);
			this.lblRol.TabIndex = 9;
			this.lblRol.Text = "Rol:";
			// 
			// cmbRol
			// 
			this.cmbRol.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cmbRol.FormattingEnabled = true;
			this.cmbRol.Items.AddRange(new object[] {
									"Administrador",
									"Jugador"});
			this.cmbRol.Location = new System.Drawing.Point(226, 257);
			this.cmbRol.Name = "cmbRol";
			this.cmbRol.Size = new System.Drawing.Size(163, 34);
			this.cmbRol.TabIndex = 10;
			// 
			// btnRegistrar
			// 
			this.btnRegistrar.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnRegistrar.Location = new System.Drawing.Point(434, 257);
			this.btnRegistrar.Name = "btnRegistrar";
			this.btnRegistrar.Size = new System.Drawing.Size(131, 48);
			this.btnRegistrar.TabIndex = 11;
			this.btnRegistrar.Text = "Registrar";
			this.btnRegistrar.UseVisualStyleBackColor = true;
			this.btnRegistrar.Click += new System.EventHandler(this.BtnRegistrarClick);
			// 
			// btnLimpiar
			// 
			this.btnLimpiar.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLimpiar.Location = new System.Drawing.Point(437, 103);
			this.btnLimpiar.Name = "btnLimpiar";
			this.btnLimpiar.Size = new System.Drawing.Size(128, 48);
			this.btnLimpiar.TabIndex = 12;
			this.btnLimpiar.Text = "Limpiar";
			this.btnLimpiar.UseVisualStyleBackColor = true;
			// 
			// pictureBox1
			// 
			this.pictureBox1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
			this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
			this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.pictureBox1.Location = new System.Drawing.Point(609, 87);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(248, 240);
			this.pictureBox1.TabIndex = 13;
			this.pictureBox1.TabStop = false;
			// 
			// txtContrasena
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
			this.ClientSize = new System.Drawing.Size(1003, 417);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.btnLimpiar);
			this.Controls.Add(this.btnRegistrar);
			this.Controls.Add(this.cmbRol);
			this.Controls.Add(this.lblRol);
			this.Controls.Add(this.txtConfirmar);
			this.Controls.Add(this.lblConfirmar);
			this.Controls.Add(this.txtEmail);
			this.Controls.Add(this.lblEmail);
			this.Controls.Add(this.lblTitulo);
			this.Controls.Add(this.texContrasena);
			this.Controls.Add(this.lblContrasena);
			this.Controls.Add(this.txtNombre);
			this.Controls.Add(this.lblNombre);
			this.Name = "txtContrasena";
			this.Text = "Proyecto12";
			this.Load += new System.EventHandler(this.TxtContrasenaLoad);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.Button btnLimpiar;
		private System.Windows.Forms.Button btnRegistrar;
		private System.Windows.Forms.ComboBox cmbRol;
		private System.Windows.Forms.Label lblRol;
		private System.Windows.Forms.TextBox txtConfirmar;
		private System.Windows.Forms.Label lblConfirmar;
		private System.Windows.Forms.TextBox txtEmail;
		private System.Windows.Forms.Label lblEmail;
		private System.Windows.Forms.Label lblTitulo;
		private System.Windows.Forms.TextBox texContrasena;
		private System.Windows.Forms.Label lblContrasena;
		private System.Windows.Forms.TextBox txtNombre;
		private System.Windows.Forms.Label lblNombre;
	}
}
