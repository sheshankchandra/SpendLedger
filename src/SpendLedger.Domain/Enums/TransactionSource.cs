namespace SpendLedger.Domain.Enums;

public enum TransactionSource
{
    Manual = 1,
    CsvImport = 2,
    AiReceipt = 3,
    AiCategorized = 4,
    SystemGenerated = 5
}
