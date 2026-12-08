namespace OrvosiRendelo.API.Exceptions;

public class PatientForExaminationNotFoundException(string taj)
    : Exception($"A megadott TAJ-számhoz ({taj}) nem tartozik beteg.");