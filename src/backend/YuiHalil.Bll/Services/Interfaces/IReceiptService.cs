namespace YuiHalil.Bll.Services.Interfaces;

public sealed record ReceiptFile(byte[] Content, string FileName);

public interface IReceiptService
{
    /// <summary>PDF receipt (dekont) of a completed transaction.</summary>
    Task<ReceiptFile> GetReceiptAsync(long transactionId, CancellationToken ct);
}
