

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace OtelRezervasyonSistemi.Models
{
    public class Oda
    {
        public int Id { get; set; }

        [Required]
        public string OdaNumarasi { get; set; } = string.Empty;

        [Required]
        public string OdaTuru { get; set; } = string.Empty;

        [Precision(18, 2)]
        public decimal Fiyat { get; set; }
        public bool MusaitMi { get; set; } = true;
    }
}