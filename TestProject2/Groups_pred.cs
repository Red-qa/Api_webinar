using FluentAssertions;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Net;
using System.Text.Json;
using TestProject2.framework;
using TestProject2.model;

namespace TestProject2
{
    public class Groups : IClassFixture<ApiTestFixture>

    {
        string sessionid = ConfigReader.sessionid;
        string eventId = ConfigReader.eventId;

        private readonly ApiTestFixture _fixture;

        public Groups(ApiTestFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact(DisplayName = "Создание и получение шаблона групп")]
        public async Task AuthUserCreateGroupSampleAndGet()
        {
            var participant1Id = 2370250;
            string participant1email = null;
            var participant2Id = 1;
            var participant2email = "sadf@df.asd";
            var descrname = "описание задачи111";
            var groupname1 = "название группы 1";

            //Запись шаблона групп 
            var requestPut = new RestRequest("api/event-sessions/" + sessionid + "/group-work-sample", Method.Put);
            var participant1 = new participant(participant1Id, participant1email);
            var participant2 = new participant(participant2Id, participant2email);
            participant[] participants = new[] { participant1, participant2 };
            var workgroup1 = new workgroup(groupname1, participants);

            workgroup[] workgroups = { workgroup1 };
            var groupworksample = new group_work_sample(workgroups, descrname, true, true, 330, false, true);

            var options1 = new JsonSerializerOptions { WriteIndented = true };
            string prettyJson = System.Text.Json.JsonSerializer.Serialize(groupworksample, options1);
            requestPut.AddStringBody(prettyJson, DataFormat.Json);
            var responsePut = await _fixture.Client.ExecuteAsync(requestPut);
            responsePut.StatusCode.Should().Be(HttpStatusCode.NoContent);


            // Get запрос проверяет запись шаблона
            var request = new RestRequest("api/event-sessions/" + sessionid + "/group-work-sample", Method.Get);

            var response = await _fixture.Client.ExecuteAsync(request);

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var data = JsonConvert.DeserializeObject<data1>(response.Content);
            data.data.description.Should().Be(descrname);

        }

        [Fact(DisplayName = "Создание шаблона групп - ошибка 400 две группы с одним именем")]
        public async Task DoubleNameGroupError()
        {
            var participant1Id = 2370250;
            string participant1email = null;
            var participant2Id = 1;
            var participant2email = "sadf@df.asd";
            var participant3Id = 1111111;
            var participant3email = "1111sadf@df.asd";
            var descrname = "описание задачи111";
            var groupname1 = "название группы 1";

            //Запись шаблона групп 
            var requestPut = new RestRequest("api/event-sessions/" + sessionid + "/group-work-sample", Method.Put);
            var participant1 = new participant(participant1Id, participant1email);
            var participant2 = new participant(participant2Id, participant2email);
            var participant3 = new participant(participant3Id, participant3email);
            participant[] participants = new[] { participant1, participant2 };
            participant[] participants2 = new[] { participant3 };

            var workgroup1 = new workgroup(groupname1, participants);
            var workgroup2 = new workgroup(groupname1, participants2);
            workgroup[] workgroups = { workgroup1,workgroup2 };
            var groupworksample = new group_work_sample(workgroups, descrname, true, true, 330, false, true);

            var options1 = new JsonSerializerOptions { WriteIndented = true };
            string prettyJson = System.Text.Json.JsonSerializer.Serialize(groupworksample, options1);
            requestPut.AddStringBody(prettyJson, DataFormat.Json);
            var responsePut = await _fixture.Client.ExecuteAsync(requestPut);
            responsePut.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            responsePut.Content.Should().Contain("Duplicate group title");

        }

        [Fact(DisplayName = "Создание шаблона групп - ошибка 400 две участников с одним email")]
        public async Task DoubleEmailGroupError()
        {
            var participant1Id = 2370250;
            string participant1email = null;
            var participant2Id = 1;
            var participant2email = "sadf@df.asd";
            var participant3Id = 1111111;
            var participant3email = "sadf@df.asd";
            var descrname = "описание задачи111";
            var groupname1 = "название группы 1";
            var groupname2 = "название группы 2";

            //Запись шаблона групп 
            var requestPut = new RestRequest("api/event-sessions/" + sessionid + "/group-work-sample", Method.Put);
            var participant1 = new participant(participant1Id, participant1email);
            var participant2 = new participant(participant2Id, participant2email);
            var participant3 = new participant(participant3Id, participant3email);
            participant[] participants = new[] { participant1, participant2 };
            participant[] participants2 = new[] { participant3 };

            var workgroup1 = new workgroup(groupname1, participants);
            var workgroup2 = new workgroup(groupname2, participants2);
            workgroup[] workgroups = { workgroup1, workgroup2 };
            var groupworksample = new group_work_sample(workgroups, descrname, true, true, 330, false, true);

            var options1 = new JsonSerializerOptions { WriteIndented = true };
            string prettyJson = System.Text.Json.JsonSerializer.Serialize(groupworksample, options1);
            requestPut.AddStringBody(prettyJson, DataFormat.Json);
            var responsePut = await _fixture.Client.ExecuteAsync(requestPut);
            responsePut.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            responsePut.Content.Should().Contain("\"Email \\u0022sadf@df.asd\\u0022 is already used\"");

        }

        [Fact(DisplayName = "Ошибка типа в поле description ")]
        public async Task DescriptionErrorType()
        {
           

            //Запись шаблона групп 
            var requestPut = new RestRequest("api/event-sessions/" + sessionid + "/group-work-sample", Method.Put);

            string prettyJson = @"{""description"":1,""isWorkgroupTitleEditable"":true,""isAutoStart"":true,""duration"":330,""workgroups"":[{""title"":""название группы 1"",""participants"":[{""email"":null,""id"":2370250},{""email"":""sadf@df.asd"",""id"":111111}]}],""isRecording"":false,""isPublic"":true}" + "\n" +@"" + "\n" +@"";

            requestPut.AddStringBody(prettyJson, DataFormat.Json);
            var responsePut = await _fixture.Client.ExecuteAsync(requestPut);
            responsePut.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            responsePut.Content.Should().Contain("This value should be of type string.");

        }

        [Fact(DisplayName = "Ошибка типа в поле isWorkgroupTitleEditableс  ")]
        public async Task isWorkgroupTitleEditableсErrorType()
        {
           

            //Запись шаблона групп 
            var requestPut = new RestRequest("api/event-sessions/" + sessionid + "/group-work-sample", Method.Put);

            string prettyJson = @"{""description"":""ss"",""isWorkgroupTitleEditable"":1,""isAutoStart"":true,""duration"":330,""workgroups"":[{""title"":""название группы 1"",""participants"":[{""email"":null,""id"":2370250},{""email"":""sadf@df.asd"",""id"":111111}]}],""isRecording"":false,""isPublic"":true}" + "\n" + @"" + "\n" + @"";

            requestPut.AddStringBody(prettyJson, DataFormat.Json);
            var responsePut = await _fixture.Client.ExecuteAsync(requestPut);
            responsePut.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            responsePut.Content.Should().Contain("This value should be of type bool");

        }

        [Fact(DisplayName = "Ошибка типа в поле isRecording")]
        public async Task isRecordingError()
        {
            var options = new RestClientOptions("https://" + ConfigReader.Environment + ".mts-link.ru");
            RestClient client = new RestClient(options);
            var loginRequest = new RestRequest("/api/login", Method.Post);
            loginRequest.AddParameter("email", "ftr9_red_user42@qa-mail.webinar.ru");
            loginRequest.AddParameter("password", "12345678");
            loginRequest.AddParameter("rememberMe", "true");
            loginRequest.AddParameter("strictDomainAccess", "true");
            loginRequest.AddParameter("host", ConfigReader.Environment + ".mts-link.ru");

            var responselogin = await client.ExecuteAsync(loginRequest);
            responselogin.StatusCode.Should().Be(HttpStatusCode.OK);

            //Запись шаблона групп 
            var requestPut = new RestRequest("api/event-sessions/" + sessionid + "/group-work-sample", Method.Put);

            string prettyJson = @"{""description"":""ss"",""isWorkgroupTitleEditable"":true,""isAutoStart"":true,""duration"":330,""workgroups"":[{""title"":""название группы 1"",""participants"":[{""email"":null,""id"":2370250},{""email"":""sadf@df.asd"",""id"":111111}]}],""isRecording"":true,""isPublic"":true}" + "\n" + @"" + "\n" + @"";

            requestPut.AddStringBody(prettyJson, DataFormat.Json);
            var responsePut = await _fixture.Client.ExecuteAsync(requestPut);
            responsePut.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            responsePut.Content.Should().Contain("NO_FEATURE_FOR_OPTION_IS_RECORDING");

         }

        [Fact(DisplayName = "Импорт групп при предварительно распределении участников")]
        public async Task InportGroups()
        {

            //Запись шаблона групп 
            var requestPut = new RestRequest("/api/events/" + eventId + "/import-group-work-sample", Method.Post);

            requestPut.AddParameter("hasHeader", "true");
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"files", "groups_sample.xls");
            requestPut.AddFile("file", filePath);
            
            requestPut.AlwaysMultipartFormData = true;

            var responsePut = await _fixture.Client.ExecuteAsync(requestPut);
            responsePut.StatusCode.Should().Be(HttpStatusCode.OK);
            var data = JsonConvert.DeserializeObject<ImportResponse>(responsePut.Content);
            data.jobId.Should().NotBeNull();

            // Get запрос проверяет запись шаблона
            await Task.Delay(1000);
            var request = new RestRequest("/api/get-group-work-sample-data-by-saved-id/"+ data.jobId, Method.Get);

            var response = await _fixture.Client.ExecuteAsync(request);

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var dataGet = JsonConvert.DeserializeObject<workgroup[]>(response.Content);
            dataGet[0].title.Should().Be("группа импорт");

        }
    }
}
