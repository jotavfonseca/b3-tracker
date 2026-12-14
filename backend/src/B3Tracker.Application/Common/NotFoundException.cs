namespace B3Tracker.Application.Common;

public sealed class NotFoundException(string message) : Exception(message);
