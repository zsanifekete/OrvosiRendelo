namespace OrvosiRendelo.API.Exceptions;

public class InvalidExaminationStatusTransitionException()
    : Exception("A vizsgálat státusza csak a következő állapotra módosítható.");