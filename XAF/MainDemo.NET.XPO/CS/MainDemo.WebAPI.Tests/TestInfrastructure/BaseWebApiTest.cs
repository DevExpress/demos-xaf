using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Hosting;
using Microsoft.OData.UriParser;
using Xunit;

namespace MainDemo.WebAPI.TestInfrastructure {
    [Collection("SharedTestHost")]
    public abstract class BaseWebApiTest : IDisposable, IAsyncLifetime {
        protected readonly SharedTestHostHolder fixture;

        public BaseWebApiTest(SharedTestHostHolder fixture) {
            this.fixture = fixture;
        }

        private WebApiClient webApiClient;
        private HttpClient httpClient;

        protected WebApiClient WebApiClient {
            get {
                ArgumentNullException.ThrowIfNull(webApiClient);
                return webApiClient;
            }
            private set => webApiClient = value;
        }
        protected HttpClient HttpClient {
            get {
                ArgumentNullException.ThrowIfNull(httpClient);
                return httpClient;
            }
            private set => httpClient = value;
        }

        protected Task<WebApiClient> CreateWebApiClientAsync(HttpClient httpClient) =>
            Task.FromResult(new WebApiClient(httpClient, true, null));

        public virtual async ValueTask InitializeAsync() {
            HttpClient = fixture.CreateClient();
            WebApiClient = await CreateWebApiClientAsync(HttpClient);
        }

        public virtual ValueTask DisposeAsync() {
            httpClient?.Dispose();
            return ValueTask.CompletedTask;
        }

        public void Dispose() {
            httpClient?.Dispose();
        }
    }
}
