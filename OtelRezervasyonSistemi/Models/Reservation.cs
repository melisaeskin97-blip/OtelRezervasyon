
using System;
using System.ComponentModel.DataAnnotations;

namespace OtelRezervasyonSistemi.Models
{
    public class Rezervasyon
    {
        public int Id { get; set; }

        [Required]
        public string MusteriAdi { get; set; } = string.Empty;

        public int OdaId { get; set; }

        public DateTime GirisTarihi { get; set; }

        public DateTime CikisTarihi { get; set; }

        public string Durum { get; set; } = "Beklemede";
    }
}