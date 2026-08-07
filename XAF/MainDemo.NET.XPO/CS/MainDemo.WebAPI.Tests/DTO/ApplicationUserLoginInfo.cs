namespace MainDemo.WebAPI.Tests.Dto {
    public class ApplicationUserLoginInfo {
        public Guid Oid { get; set; }
        public string LoginProviderName { get; set; }
        public string ProviderUserKey { get; set; }
    }
}
