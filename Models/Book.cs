namespace Books.Models
{
    public class Book
    {
        public int Id { get; set; }
        
        public string Judul { get; set; } = string.Empty;
        
        public string Penulis { get; set; } = string.Empty;
        
        public int tahunTerbit { get; set; }

        public string tersedia { get; set; } = "Tersedia";
    }
}
