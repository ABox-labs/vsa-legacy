namespace Sample;

public static class PayLimits {
    // Violation that only the source shows: the compiler copies the const value into the IL, so the DLL has no use.
    public static int MaxMemo() => AddNoteLimits.MaxLength;
}
