using Microsoft.EntityFrameworkCore;
using MvcNetCoreCryptography.Data;
using MvcNetCoreCryptography.Helpers;
using MvcNetCoreCryptography.Models;

namespace MvcNetCoreCryptography.Repositories
{

    #region BBDD
//    create table USERS
//(IDUSUARIO INT PRIMARY KEY NOT NULL
//, NOMBRE NVARCHAR(50)
//, EMAIL NVARCHAR(100)
//, IMAGEN NVARCHAR(250)
//, SALT NVARCHAR(50)
//, PASS VARBINARY(MAX))

//select* from USERS
    #endregion

    public class RepositoryUsuarios
    {
        private UsuariosContext context;

        public RepositoryUsuarios(UsuariosContext context)
        {
            this.context = context;
        }

        private async Task<int> GetMaxIdUsuarioAsync()
        {
            if(this.context.Usuarios.Count() == 0)
            {
                return 1;
            }
            else
            {
                return await this.context.Usuarios.MaxAsync(z => z.IdUsuario) + 1;
            }
        }

        public async Task RegisterUserAsync(string nombre, string email, string imagen, string password)
        {
            Usuario user = new Usuario();
            user.IdUsuario = await this.GetMaxIdUsuarioAsync();
            user.Nombre = nombre;
            user.Imagen = imagen;
            user.Email = email;
            //CADA USUARIO TIENE SU PROPIO SALT
            user.Salt = HelperTools.GenerateSalt();
            user.Password = HelperCryptography.EncryptPassword(password, user.Salt);
            await this.context.Usuarios.AddAsync(user);
            await this.context.SaveChangesAsync();
        }

        //NECESITAMOS UN METODO PARA VALIDAR AL USUARIO
        //MEDIANTE SU LOGIN Y PASSWORD.
        //PARA LA VALIDACION DE USUARIOS SIEMPRE DEBEMOS HACERLO
        //MEDIANTE CAMPOS UNIQUE: (email, username, nif...)
        public async Task<Usuario> LogInUserAsync(string email, string password)
        {
            //PRIMERO BUSCAMOS SI EXISTE EL REGISTRO DEL USER
            var consulta = from datos in this.context.Usuarios
                           where datos.Email == email
                           select datos;
            Usuario user = await consulta.FirstOrDefaultAsync();
            if ( user == null )
            {
                return null;
            }
            else
            {
                //SI EXISTE, NECESITAMOS EL SALT DEL USUARIO
                string salt = user.Salt;
                //CIFRAMOS EL PASSWORD CON SU SALT A NIVEL DE BYTE[]
                byte[] temp = HelperCryptography.EncryptPassword(password, salt);
                //RECUPERAMOS LOS BYTES[] DEL PASSWORD DE LA BBDD
                byte[] passBytes = user.Password;
                bool response = HelperTools.CompareArrays(temp, passBytes);
                if (response)
                {
                    return user;
                }
                else
                {
                    return null;
                }
            }
        }
    }
}
