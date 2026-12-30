using System.Net;
using System.Net.Mail;

namespace StokTakipSistemi.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task KritikStokMailiGonderAsync(string parcaAdi, string parcaKodu, int stokMiktari, int kritikEsik)
        {
            var ayarlar = _config.GetSection("EmailAyarlari");
            var smtpSunucu = ayarlar["SmtpSunucu"];
            var smtpPort = int.Parse(ayarlar["SmtpPort"] ?? "587");
            var gonderici = ayarlar["GondericiEmail"];
            var sifre = ayarlar["GondericiSifre"];
            var alici = ayarlar["YoneticiEmail"];

            if (string.IsNullOrWhiteSpace(gonderici) || string.IsNullOrWhiteSpace(alici))
            {
                _logger.LogWarning("Email ayarları eksik, kritik stok maili gönderilemedi: {ParcaKodu}", parcaKodu);
                return;
            }

            var konu = $"[KRİTİK STOK UYARISI] {parcaAdi} ({parcaKodu})";
            var govde = $"""
                Sayın Sistem Yöneticisi,

                Aşağıdaki parçanın stok miktarı kritik eşiğin altına düşmüştür.

                Parça Kodu : {parcaKodu}
                Parça Adı  : {parcaAdi}
                Mevcut Stok: {stokMiktari}
                Kritik Eşik: {kritikEsik}

                Lütfen ilgili tedarik işlemlerini başlatınız.

                Stok Takip Sistemi
                """;

            using var client = new SmtpClient(smtpSunucu, smtpPort)
            {
                Credentials = new NetworkCredential(gonderici, sifre),
                EnableSsl = true
            };

            using var mesaj = new MailMessage(gonderici, alici, konu, govde);
            await client.SendMailAsync(mesaj);

            _logger.LogInformation("Kritik stok maili gönderildi: {ParcaKodu} (Stok: {Stok}, Eşik: {Esik})", parcaKodu, stokMiktari, kritikEsik);
        }
    }
}
