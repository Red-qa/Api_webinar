using FluentAssertions;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using TestProject2.framework;
using TestProject2.model;


namespace TestProject2
{
    public class Groups_after : IClassFixture<ApiTestFixture>
    {
        string sessionid = "3021940932";
        string eventId = ConfigReader.eventId;

        private readonly ApiTestFixture _fixture;

        public Groups_after(ApiTestFixture fixture)
        {
            _fixture = fixture;
        }

        public async void NewGroupWorkSample() {
            /*var participant1Id = 1;
            var participant2Id = 2;
            var participant3Id = 3;
            */
            string participant1email = "asdasd@asd.asd";
            var participant2email = "sadf@df.asd";
            var participant3email = "111111f@df.asd";
            var descrname = "описание задачи111";
            var groupname1 = "название группы 1";
            var groupname2 = "название группы 2";
            var groupname3 = "название группы 3";
            var participant1 = new participant(2527228, participant1email);
            var participant2 = new participant(2527226, participant2email);
            var participant3 = new participant(2527227, participant3email);
            participant[] participants1 = new[] { participant1 };
            participant[] participants2 = new[] { participant2 };
            participant[] participants3 = new[] { participant3 };
            var workgroup1 = new workgroup(groupname1, participants1);
            var workgroup2 = new workgroup(groupname2, participants2);
            var workgroup3 = new workgroup(groupname3, participants3);
            workgroup[] workgroups = { workgroup1, workgroup2, workgroup3 };
            var groupworksample = new group_work_sample(workgroups, descrname, true, true, 330, false, true);

            //Проверяем есть ли активная групповая работа и останавливаем если да
            var requestGet1 = new RestRequest("api/eventSessions/" + sessionid + "/groupWorks/active", Method.Get);
            var responseGet1 = await _fixture.Client.ExecuteAsync(requestGet1);
           // responseGet1.StatusCode.Should().Be(HttpStatusCode.OK);
            if (responseGet1.StatusCode.Equals(HttpStatusCode.OK))
            {
                GroupWorkActive ActiveGroup1 = JsonConvert.DeserializeObject<GroupWorkActive>(responseGet1.Content);
                var groupWorkId1 = ActiveGroup1.workgroups[0].groupWorkId;
                //остановить групповую работу
                var requestPatchStop = new RestRequest("api/groupWorks/" + groupWorkId1 + "/stop", Method.Patch);
                var responsePatchStop = await _fixture.Client.ExecuteAsync(requestPatchStop);

                responsePatchStop.StatusCode.Should().Be(HttpStatusCode.NoContent);
            }

            var optionsgroupworksample = new JsonSerializerOptions { WriteIndented = true };
            string prettyJsongroupworksample = System.Text.Json.JsonSerializer.Serialize(groupworksample, optionsgroupworksample);

            //создать шаблон групп
            var requestPutGroupSample = new RestRequest("api/event-sessions/" + sessionid + "/group-work-sample", Method.Put);

            requestPutGroupSample.AddStringBody(prettyJsongroupworksample, DataFormat.Json);

            var responseutGroupSample = await _fixture.Client.ExecuteAsync(requestPutGroupSample);
            responseutGroupSample.StatusCode.Should().Be(HttpStatusCode.NoContent);
            
            //применить группы
            var requestPostApply = new RestRequest("api/event-sessions/" + sessionid + "/group-work-sample-apply", Method.Post);
           
                var responsePostApply = await _fixture.Client.ExecuteAsync(requestPostApply);

                responsePostApply.StatusCode.Should().Be(HttpStatusCode.NoContent);
           
            
            Thread.Sleep(1000);
          //  return groupworksample;
        }
        [Fact(DisplayName = "Запрос активных групп")]
        public async Task ActiveGroupRequest()
        {

            //создать шаблон групп

            NewGroupWorkSample();
            Thread.Sleep(1000);
            
            //Запрос активных групп
            var requestGet = new RestRequest("api/eventSessions/" + sessionid + "/groupWorks/active", Method.Get);
           
          
            var responseGet = await _fixture.Client.ExecuteAsync(requestGet);
            
            responseGet.StatusCode.Should().Be(HttpStatusCode.OK);
            GroupWorkActive ActiveGroup = JsonConvert.DeserializeObject<GroupWorkActive>(responseGet.Content);

            var groupWorkId = ActiveGroup.workgroups[0].groupWorkId;

            var requestPut = new RestRequest("api/groups-works/" + groupWorkId + "/work-groups", Method.Put);

            var options1 = new JsonSerializerOptions {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
            string prettyJson = "{\"workgroups\":" + System.Text.Json.JsonSerializer.Serialize(ActiveGroup.workgroups, options1) + "}";
            requestPut.AddStringBody(prettyJson, DataFormat.Json);
            var responsePut = await _fixture.Client.ExecuteAsync(requestPut);
         
            responsePut.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact(DisplayName = "Смена группы участником")]
        public async Task ChangeGroupByParticipant()
        {
           NewGroupWorkSample();
           Thread.Sleep(3000);

            //Запрос активных групп
            var requestGet = new RestRequest("api/eventSessions/" + sessionid + "/groupWorks/active", Method.Get);


            var responseGet = await _fixture.Client.ExecuteAsync(requestGet);

            responseGet.StatusCode.Should().Be(HttpStatusCode.OK);
            GroupWorkActive ActiveGroup = JsonConvert.DeserializeObject<GroupWorkActive>(responseGet.Content);

            var groupWorkId = ActiveGroup.workgroups[0].groupWorkId;

            var requestPut = new RestRequest("api/groups-works/" + groupWorkId + "/work-groups", Method.Put);

            //формируем тело запроса
            //очищаю первую группу и добавляю во вторую участника из первой
            var particioantid0 = ActiveGroup.workgroups[0].participantIds[0];
            ActiveGroup.workgroups[0].participantIds[0] = 0;
            var particioantid1 = ActiveGroup.workgroups[1].participantIds[0];
            ActiveGroup.workgroups[1].participantIds = new int[2];
            ActiveGroup.workgroups[1].participantIds[0] = particioantid0;
            ActiveGroup.workgroups[1].participantIds[1] = particioantid1;
            ActiveGroup.workgroups[1].participants = new participant[2];
            ActiveGroup.workgroups[1].participants[0] = new participant(particioantid0);
            ActiveGroup.workgroups[1].participants[1] = new participant(particioantid1);
            var options1 = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
            string prettyJson = "{\"workgroups\":" + System.Text.Json.JsonSerializer.Serialize(ActiveGroup.workgroups, options1) + "}";
            requestPut.AddStringBody(prettyJson, DataFormat.Json);
            var responsePut = await _fixture.Client.ExecuteAsync(requestPut);
            //  Console.WriteLine(responseGet.Content);
            responsePut.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact(DisplayName = "Изменение имени группы")]
        public async Task ChangeNameGroup()
        {
            NewGroupWorkSample();
            Thread.Sleep(1000);

            //Запрос активных групп
            var requestGet = new RestRequest("api/eventSessions/" + sessionid + "/groupWorks/active", Method.Get);


            var responseGet = await _fixture.Client.ExecuteAsync(requestGet);

            responseGet.StatusCode.Should().Be(HttpStatusCode.OK);
            GroupWorkActive ActiveGroup = JsonConvert.DeserializeObject<GroupWorkActive>(responseGet.Content);

            var groupWorkId = ActiveGroup.workgroups[0].groupWorkId;

            var requestPut = new RestRequest("api/groups-works/" + groupWorkId + "/work-groups", Method.Put);

            //формируем тело запроса
            ActiveGroup.workgroups[0].title = "New Group Change";
            var options1 = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
            string prettyJson = "{\"workgroups\":" + System.Text.Json.JsonSerializer.Serialize(ActiveGroup.workgroups, options1) + "}";

            requestPut.AddStringBody(prettyJson, DataFormat.Json);

            var responsePut = await _fixture.Client.ExecuteAsync(requestPut);
            
            responsePut.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var requestGetNew = new RestRequest("api/eventSessions/" + sessionid + "/groupWorks/active", Method.Get);


            var responseGetNew = await _fixture.Client.ExecuteAsync(requestGetNew);

            responseGetNew.StatusCode.Should().Be(HttpStatusCode.OK);
            GroupWorkActive ActiveGroupNew = JsonConvert.DeserializeObject<GroupWorkActive>(responseGetNew.Content);
            
            ActiveGroupNew.workgroups[0].title.Should().Be("New Group Change");

        }
    }
}
