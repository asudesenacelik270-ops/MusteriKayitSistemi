using System;
using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.DTOs
{
    public class RezervasyonOlusturDto
    {
        public int MusteriId { get; set; }
        public int SeansId { get; set; }

        [Required(ErrorMessage = "Koltuk numarası boş bırakılamaz.")]
        [StringLength(10, ErrorMessage = "Koltuk numarası en fazla 10 karakter olabilir.")]
        public string KoltukNo { get; set; } = string.Empty;

        [StringLength(30, ErrorMessage = "Durum en fazla 30 karakter olabilir.")]
        public string? Durum { get; set; }

        public DateTime? OlusturmaTarihi { get; set; }
    }

    public class RezervasyonGuncelleDto
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public int SeansId { get; set; }

        [Required(ErrorMessage = "Koltuk numarası boş bırakılamaz.")]
        [StringLength(10, ErrorMessage = "Koltuk numarası en fazla 10 karakter olabilir.")]
        public string KoltukNo { get; set; } = string.Empty;

        [StringLength(30, ErrorMessage = "Durum en fazla 30 karakter olabilir.")]
        public string? Durum { get; set; }

        public DateTime? OlusturmaTarihi { get; set; }
    }

    public class RezervasyonListeleDto
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public int SeansId { get; set; }
        public string KoltukNo { get; set; } = string.Empty;
        public string Durum { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; }
    }
}
