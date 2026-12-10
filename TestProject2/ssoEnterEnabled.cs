using FluentAssertions;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Data.SqlTypes;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using TestProject2.framework;
using TestProject2.model;
using static System.Net.Mime.MediaTypeNames;


namespace TestProject2
{
    public class ssoEnterEnabled : IClassFixture<ApiTestFixture>
    {
        string sessionid_null = "3862114079";
        string eventid_null = "3872334107";
        string sessionid_true = "3862115542";
        string eventid_true = "3872334733";
        string sessionid_false = "3862116492";
        string eventid_false = "3872336681";
        // string eventId = ConfigReader.eventId;

        private readonly ApiTestFixture _fixture;

        public ssoEnterEnabled(ApiTestFixture fixture)
        {
            _fixture = fixture;
        }

        
        [Fact(DisplayName = "GET /event/{eventId}_NULL")]
        public async Task event_id_NULL()
        {

           
            
            //Запрос активных групп
            var requestGet = new RestRequest("api/event/" + eventid_null, Method.Get);
           
          
            var responseGet = await _fixture.Client.ExecuteAsync(requestGet);
            string text = responseGet.Content;
            string substring = "\"ssoEnterEnabled\":null";
       
            int count = Regex.Matches(text, substring, RegexOptions.IgnoreCase).Count;
            Console.WriteLine($"Count: {count}");
            responseGet.StatusCode.Should().Be(HttpStatusCode.OK);
            Assert.Equal(2, count);

        }
        [Fact(DisplayName = "GET /eventsession/{eventsession_Id}_NULL")]
        public async Task eventSessions_ID_NULL()
        {



            var requestGet = new RestRequest("api/eventsession/" + sessionid_null, Method.Get);


            var responseGet = await _fixture.Client.ExecuteAsync(requestGet);
            string text = responseGet.Content;
            string substring = "\"ssoEnterEnabled\":null";

            int count = Regex.Matches(text, substring, RegexOptions.IgnoreCase).Count;
            Console.WriteLine($"Count: {count}");
            responseGet.StatusCode.Should().Be(HttpStatusCode.OK);
            Assert.Equal(3, count);

        }
        [Fact(DisplayName = "GET /event/{eventId}_true")]
        public async Task event_id_true()
        {

            var requestGet = new RestRequest("api/event/" + eventid_true, Method.Get);


            var responseGet = await _fixture.Client.ExecuteAsync(requestGet);
            string text = responseGet.Content;
            string substring = "\"ssoEnterEnabled\":true";

            int count = Regex.Matches(text, substring, RegexOptions.IgnoreCase).Count;
            Console.WriteLine($"Count: {count}");
            responseGet.StatusCode.Should().Be(HttpStatusCode.OK);
            Assert.Equal(2, count);

        }
        [Fact(DisplayName = "GET /eventsession/{eventsession_Id}_true")]
        public async Task eventSessions_ID_TRUE()
        {

            var requestGet = new RestRequest("api/eventsession/" + sessionid_true, Method.Get);


            var responseGet = await _fixture.Client.ExecuteAsync(requestGet);
            string text = responseGet.Content;
            string substring = "\"ssoEnterEnabled\":true";

            int count = Regex.Matches(text, substring, RegexOptions.IgnoreCase).Count;
            Console.WriteLine($"Count: {count}");
            responseGet.StatusCode.Should().Be(HttpStatusCode.OK);
            Assert.Equal(3, count);

        }
        [Fact(DisplayName = "GET /event/{eventId}_false")]
        public async Task event_id_false()
        {

            var requestGet = new RestRequest("api/event/" + eventid_false, Method.Get);


            var responseGet = await _fixture.Client.ExecuteAsync(requestGet);
            string text = responseGet.Content;
            string substring = "\"ssoEnterEnabled\":false";

            int count = Regex.Matches(text, substring, RegexOptions.IgnoreCase).Count;
            Console.WriteLine($"Count: {count}");
            responseGet.StatusCode.Should().Be(HttpStatusCode.OK);
            Assert.Equal(2, count);

        }
        [Fact(DisplayName = "GET /eventsession/{eventsession_Id}_false")]
        public async Task eventSessions_ID_false()
        {

            var requestGet = new RestRequest("api/eventsession/" + sessionid_false, Method.Get);


            var responseGet = await _fixture.Client.ExecuteAsync(requestGet);
            string text = responseGet.Content;
            string substring = "\"ssoEnterEnabled\":false";

            int count = Regex.Matches(text, substring, RegexOptions.IgnoreCase).Count;
            Console.WriteLine($"Count: {count}");
            responseGet.StatusCode.Should().Be(HttpStatusCode.OK);
            Assert.Equal(3, count);

        }

    }
}
