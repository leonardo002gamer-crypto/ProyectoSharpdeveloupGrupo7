using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto12
{

	
	public partial class txtContrasena : Form
	{
		private static List<Usuario> listaUsuarios = new List<Usuario>();
		
		
		public txtContrasena()
		{
			
		
			InitializeComponent();
			
		
			
			
		}
		
		void TxtContrasenaLoad(object sender, EventArgs e)
		{
			
		}
		
		void TxtNombreTextChanged(object sender, EventArgs e)
		{
			
		}
		
		void BtnRegistrarClick(object sender, EventArgs e)
		{

				    // 1. Obtener valores de los campos
				    string nombre = txtNombre.Text.Trim();
				    string email = txtEmail.Text.Trim();
				    string contrasena = texContrasena.Text;
				    string confirmar = txtConfirmar.Text;
					string rol = cmbRol.SelectedItem != null ? cmbRol.SelectedItem.ToString() : "";
				
				    // 2. Validar que ningún campo obligatorio esté vacío
				    if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(email) ||
				        string.IsNullOrEmpty(contrasena) || string.IsNullOrEmpty(confirmar) ||
				        string.IsNullOrEmpty(rol))
				    {
				        MessageBox.Show("Todos los campos son obligatorios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				        return;
				    }
				
				    // 3. Validar formato básico de email (debe contener @ y .)
				    if (!email.Contains("@") || !email.Contains("."))
				    {
				        MessageBox.Show("Ingrese un correo electrónico válido (ejemplo@dominio.com).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				        return;
				    }
				
				    // 4. Validar que las contraseñas coincidan
				    if (contrasena != confirmar)
				    {
				        MessageBox.Show("Las contraseñas no coinciden.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				        return;
				    }
				
				    // 5. Validar que la contraseña tenga al menos 4 caracteres (puedes cambiar la longitud)
				    if (contrasena.Length < 4)
				    {
				        MessageBox.Show("La contraseña debe tener al menos 4 caracteres.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				        return;
				    }
				
				    // 6. Validar que el email no esté ya registrado
				    // Verificar si el email ya está registrado (sin usar LINQ)
					bool existe = false;
					foreach (Usuario u in listaUsuarios)
						{
					// Comparar emails sin importar mayúsculas/minúsculas
					if (u.Email.ToLower() == email.ToLower())
					{
						existe = true;
						break;
						 }
						}
				
				    // 7. Crear nuevo usuario y agregarlo a la lista
				    Usuario nuevoUsuario = new Usuario
				    {
				        Nombre = nombre,
				        Email = email,
				        Contrasena = contrasena,   // En un proyecto real se encriptaría, pero por ahora simple
				        Rol = rol
				    };
				    listaUsuarios.Add(nuevoUsuario);
				
				    // 8. Mostrar mensaje de éxito
					MessageBox.Show("Usuario " + nombre + " registrado exitosamente como " + rol + ".", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
				
				    // 9. (Opcional) Limpiar campos después de registrar
				    LimpiarCampos();
				}
				
				// Método auxiliar para limpiar los campos
				private void LimpiarCampos()
				{
				    txtNombre.Clear();
				    txtEmail.Clear();
				    texContrasena.Clear();
				    txtConfirmar.Clear();
				    cmbRol.SelectedIndex = -1;  // ninguno seleccionado
						
		}
	}
}
