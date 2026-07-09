namespace Ericsson.Core.Models.RedisCache
{
    /// <summary>
    /// Entities used for sharing user's selected market & selected ebiz account Id between sites.
    /// </summary>
    public class Customer
    {
        public string Signum { get; set; }
        public string Browser { get; set; }
        public CustomerProfile CustomerProfile { get; set; }

        public Customer(string signum, string browser, CustomerProfile profile)
        {
            this.Signum = signum;
            this.Browser = browser;
            this.CustomerProfile = profile;
        }

        public Customer()
        {
        }
    }

    public enum Browser
    {
        ff,
        ie,
        cr,
        sf
    }
}
