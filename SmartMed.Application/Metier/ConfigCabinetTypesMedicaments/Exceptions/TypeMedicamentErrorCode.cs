namespace SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Exceptions
{
    public enum TypeMedicamentErrorCode
    {
        None = 0,

        // Type Médicament
        TypeMedicamentNotFound = 1,
        TypeMedicamentAlreadyExists = 2,

        // Général
        DatabaseError = 10,
        ValidationError = 11
    }
}
