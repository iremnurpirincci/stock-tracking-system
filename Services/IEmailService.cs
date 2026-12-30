namespace StokTakipSistemi.Services
{
    public interface IEmailService
    {
        Task KritikStokMailiGonderAsync(string parcaAdi, string parcaKodu, int stokMiktari, int kritikEsik);
    }
}
