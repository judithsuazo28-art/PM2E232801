using System;
using SQLite;

namespace PM2E232801.Models
{
    public class Sitios
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public double Latitud { get; set; }

        public double Longitud { get; set; }

        public string? FotoBase64 { get; set; }
    }
}