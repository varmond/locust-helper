using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Company.Models;
using Xunit;

namespace LocustHelper.Tests
{
    // The scheduling site returns "declined" as an object when there are declines
    // and as an array when there are none.
    public class StatusConverterTests
    {
        private static Status Parse(string status) =>
            JsonSerializer.Deserialize<List<Schedule>>(
                $"[{{\"date\":\"2023-01-02\",\"shifts\":[\"Morning\",\"Noon\"],\"status\":{status},\"hasResults\":true}}]")[0].status;

        [Fact]
        public void Reads_declined_volunteers_keyed_by_shift_index()
        {
            var status = Parse("{\"accepted\":{\"0\":[{\"name\":\"Sam Example\"}]},\"declined\":{\"1\":[{\"name\":\"Alex Example\"}]}}");

            var entry = Assert.Single(status.Declined);
            Assert.Equal("1", entry.Key);
            Assert.Equal("Alex Example", Assert.Single(entry.Value).name);
        }

        [Theory]
        [InlineData("{\"declined\":[]}")]
        [InlineData("{\"accepted\":[],\"declined\":[]}")]
        [InlineData("{\"declined\":[],\"accepted\":{\"0\":[]}}")]
        public void Empty_array_means_no_declines(string json)
        {
            Assert.Empty(Parse(json).Declined);
        }

        [Fact]
        public async Task Reads_declines_given_as_an_array_of_objects()
        {
            var parse = Task.Run(() => Parse("{\"declined\":[{\"1\":[{\"name\":\"Alex Example\"}]}]}"));
            Assert.Same(parse, await Task.WhenAny(parse, Task.Delay(3000)));

            var entry = Assert.Single((await parse).Declined);
            Assert.Equal("1", entry.Key);
            Assert.Equal("Alex Example", Assert.Single(entry.Value).name);
        }

        [Fact]
        public void Rejects_an_unexpected_declined_value()
        {
            Assert.Throws<JsonException>(() => Parse("{\"declined\":5}"));
        }
    }
}
