public class MedicineNotFoundException : Exception
{
    public MedicineNotFoundException(string message) : base(message) { }
}

public class InsufficientStockException : Exception
{
    public InsufficientStockException(string message) : base(message) { }
}

public class InvalidQuantityException : Exception
{
    public InvalidQuantityException(string message) : base(message) { }
}

public class AccessDeniedException : Exception
{
    public AccessDeniedException(string message) : base(message) { }
}
