using System.Timers;

namespace Cun.Optica.Core.Application.Const
{
    public static class ApplicationConst
    {
        #region Status
        public const bool Ok = true;
        public const bool Bad = false;
        #endregion

        #region Messages DB
       public const string Empty = "";

        // Users
        public const string LoginSuccess = "Inicio de sesión exitoso.";
        public const string UserNotFound = "Usuario no encontrado.";
        public const string CredentialsError = "Credenciales incorrectas.";
        public const string UserDuplicated = "El usuario ya está registrado.";
        public const string RegisterCompleted = "Registro completado con éxito.";
        public const string UsersNotData = "No se encontraron usuarios registrados.";
        public const string UsersUpdate = "El usuario fue actualizado correctamente.";
        public const string UsersUpdatePassword = "El usuario fue actualizado correctamente.";
        public const string UsersUpdateProfile = "El perfil del usuario fue actualizado correctamente.";
        public const string UsersUpdateStatus = "El estado del usuario fue actualizado correctamente.";
        public const string SecretKeyInvalid = "Clave secreta incorrecta. No tiene autorización para crear este usuario.";

        // Glass Type
        public const string GlassesTypeDuplicated = "El tipo de montura ya está registrado.";
        public const string GlassesTypeSuccess = "Tipo de montura creado con éxito.";
        public const string GlassesTypeNotFound = "Tipos de montura no encontrados.";
        public const string GlassesTypeNotData = "No se encontraron tipos de montura.";
        public const string GlassesTypeUpdate = "El tipo de montura fue actualizado correctamente.";

        // Lens Type
        public const string LensTypeDuplicated = "El tipo de lente ya está registrado.";
        public const string LensTypeSuccess = "Tipo de lente creado con éxito.";
        public const string LensTypeNotFound = "Tipos de lente no encontrados.";
        public const string LensTypeNotData = "No se encontraron tipos de lente.";
        public const string LensTypeUpdate = "El tipo de lente fue actualizado correctamente.";

        //Patients
        public const string PatientSuccess = "Paciente creado con éxito.";
        public const string PatientNotFound = "Paciente no encontrado.";
        public const string PatientUpdate = "El paciente fue actualizado correctamente.";
        public const string PatientUpdateStatus = "El estado del paciente fue actualizado correctamente.";

        //Prescription
        public const string PrescriptionSuccess = "Prescripción creada con éxito.";
        public const string PrescriptionNotFound = "No se encontro ninguna prescripción registrada.";
        public const string PrescriptionNotData = "El usuario no cuenta con ninguna prescripción.";

        //Catalogs
        public const string CatalogsSuccess = "Registro creado con éxito.";
        public const string CatalogsNotFound = "No se encontro ningun registro creado.";
        public const string CatalogsNotData = "Registros no encontrados.";
        public const string CatalogsDuplicated = "Registro duplicado.";
        public const string CatalogsUpdate = "Registro actualizado con exito.";

        //Profiles
        public const string ProfileSuccess = "Perfil creada con éxito.";
        public const string ProfileNotFound = "No se encontro ningun perfil creado.";
        public const string ProfileDuplicated = "El perfil ya está registrado.";
        public const string ProfileUpdate = "Perfil actualizado con éxito.";

        //Document Type
        public const string DocumentTypeSuccess = "Tipo de documento creado con éxito.";
        public const string DocumentTypeNotFound = "No se encontró ningún tipo de documento creado.";
        public const string DocumentTypeDuplicated = "El tipo de documento ya está registrado.";
        public const string DocumentTypeUpdate = "Tipo de documento actualizado con éxito.";

        //MaritalStatuses
        public const string MaritalStatusSuccess = "Estado civil creado con éxito.";
        public const string MaritalStatusNotFound = "No se encontró ningún estado civil creado.";
        public const string MaritalStatusDuplicated = "El estado civil ya está registrado.";
        public const string MaritalStatusUpdate = "Estado civil actualizado con éxito.";

        //Gender
        public const string GenderSuccess = "Género creado con éxito.";
        public const string GenderNotFound = "No se encontró ningún género creado.";
        public const string GenderDuplicated = "El género ya está registrado.";
        public const string GenderUpdate = "Género actualizado con éxito.";

        //Linkage Type
        public const string LinkageTypeSuccess = "Tipo de vínculo creado con éxito.";
        public const string LinkageTypeNotFound = "No se encontró ningún tipo de vínculo creado.";
        public const string LinkageTypeDuplicated = "El tipo de vínculo ya está registrado.";
        public const string LinkageTypeUpdate = "Tipo de vínculo actualizado con éxito.";

        //Relationship
        public const string RelationshipSuccess = "Relación creada con éxito.";
        public const string RelationshipNotFound = "No se encontró ninguna relación creada.";
        public const string RelationshipDuplicated = "La relación ya está registrada.";
        public const string RelationshipUpdate = "Relación actualizada con éxito.";

        //Payment Method
        public const string PaymentMethodSuccess = "Método de pago creado con éxito.";
        public const string PaymentMethodNotFound = "No se encontró ningún método de pago creado.";
        public const string PaymentMethodDuplicated = "El método de pago ya está registrado.";
        public const string PaymentMethodUpdate = "Método de pago actualizado con éxito.";

        //Payment Method
        public const string InvoiceSuccess = "Factura creada con éxito.";
        public const string InvoiceNotFound = "No se encontró ningúna factura creada.";
        #endregion

        #region Type Image
        public const string Glasses = "Glasses";
        public const string Lens = "Lens";
        #endregion
    }
}
