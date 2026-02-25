using ZD3.ModelsDB;

namespace ZD3
{
    public static class Data
    {
        public static User CurrentUser { get; set; }
        public static bool IsGuest { get; set; } = false;
        public static Product CurrentProduct { get; set; }
        public static Order CurrentOrder { get; set; }
    }
}