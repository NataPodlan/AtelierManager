namespace AtelierManager.API.Data;

// Общая оболочка всех SQL-транзакций. body и result — только константы из кода.
public static class SqlTransactionText
{
    public static string Wrap(string body, string result = "")
    {
        return $"""
            SET XACT_ABORT ON;
            SET NOCOUNT ON;
            BEGIN TRY
                BEGIN TRANSACTION;
                {body}
                COMMIT TRANSACTION;
                {result}
            END TRY
            BEGIN CATCH
                IF @@TRANCOUNT > 0
                    ROLLBACK TRANSACTION;
                THROW;
            END CATCH;
            """;
    }
}
