using Xunit;
using engine.External.Recon;

namespace engine.Tests
{
    public class SubDomainTests
    {
        [Theory]
        [InlineData("https://example.com", "example.com")]
        [InlineData("http://www.example.com", "example.com")]
        [InlineData("www.testsite.org", "testsite.org")]
        [InlineData("plainsite.net", "plainsite.net")]
        public void Filter_ShouldCleanDomainCorrectly(string input, string expected)
        {
            string result = SubDomainFilterWrapper.Filter(input);
            Assert.Equal(expected, result);
        }
    }

    internal static class SubDomainFilterWrapper
    {
        public static string Filter(string domain)
        {
            var filterMethod = typeof(SubDomain)
                .GetMethod("Filter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

            return (string)filterMethod.Invoke(null, new object[] { domain });
        }
    }
}
