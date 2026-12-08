namespace OrvosiRendelo.API.Exceptions;

public class PatientNotFoundException(int id)
    : Exception($"A(z) {id} azonosítójú beteg nem található.");