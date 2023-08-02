namespace WpfMVVMSample.Models
{
    public class User
    {
        public int UserId { get; internal set; }
        public string FirstName { get; internal set; }
        public string LastName { get; internal set; }
        public string City { get; internal set; }
        public string State { get; internal set; }
        public string Country { get; internal set; }
    }
}