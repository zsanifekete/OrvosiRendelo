namespace OrvosiRendelo.API.Exceptions;

public class ExaminationNotFoundException(int id)
    : Exception($"A(z) {id} azonosítójú vizsgálat nem található.");