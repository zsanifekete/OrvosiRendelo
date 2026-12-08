namespace OrvosiRendelo.API.Exceptions;

public class PatientHasExaminationsException(int id)
    : Exception($"A(z) {id} azonosítójú beteg nem törölhető, mert vizsgálatok tartoznak hozzá.");