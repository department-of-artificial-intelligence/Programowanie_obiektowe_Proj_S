namespace Services;

// Thrown when something with the same unique value (customer email, lot name, slot number in a lot) already exists.
public class AlreadyExistsException(string message) : Exception(message);
