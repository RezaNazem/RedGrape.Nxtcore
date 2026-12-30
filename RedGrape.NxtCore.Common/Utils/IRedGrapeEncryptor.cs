namespace RedGrape.NxtCore.Common.Utils
{
    public interface IRedGrapeEncryptor
    {
        string EncryptString(string text);
        string DecryptString(string cipherText);
    }
}
