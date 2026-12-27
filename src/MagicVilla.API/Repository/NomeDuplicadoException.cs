namespace MagicVilla.API.Repository;

public class NomeDuplicadoException(Exception innerException)
    : Exception("Já existe uma vila com esse nome.", innerException);
