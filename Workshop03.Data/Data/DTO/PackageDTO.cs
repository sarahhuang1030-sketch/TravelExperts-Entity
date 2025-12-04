namespace Workshop03.Data.Data.DTO
{
    public class PackageDTO
    {
        public int PackageId { get; set; }
        public string PkgName { get; set; } = null!;
        public DateTime? PkgStartDate { get; set; }
        public DateTime? PkgEndDate { get; set; }
        public string? PkgDesc { get; set; }
        public decimal PkgBasePrice { get; set; }
        public decimal? PkgAgencyCommission { get; set; }
    }
}
