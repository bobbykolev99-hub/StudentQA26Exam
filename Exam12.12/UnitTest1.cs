using Exam12._12;
using RestSharp;
using System.Net;
using System.Text.Json;
using RestSharp.Authenticators;
using Exam12._12.DTO;
using Microsoft.ApplicationInsights.Extensibility.Implementation;

namespace Exam12._12
{
    public class Tests
    {
        private const string BaseUrl = "http://144.91.123.158:100";

        //acc authentication
        private const string Username = "BobbyBik";
        private const string Password = "1234567890";

        private static RestClient _client;
        private static string? _storyId;

        [OneTimeSetUp]
        public async Task Authentication()
        {
            var loginClient = new RestClient(BaseUrl);
            var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
            loginRequest.AddJsonBody(new { username = Username, password = Password });


            loginRequest.AddJsonBody(new


            {
                username = Username,
                password = Password
            });
            RestResponse<AuthenticationDTO> loginResponse = await loginClient.ExecuteAsync<AuthenticationDTO>(loginRequest);
            Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Authentication failed.");
            Assert.That(loginResponse.Data.AccessToken, Is.Not.Null, "Authentication response is null.");

            using JsonDocument jsonDoc = JsonDocument.Parse(loginResponse.Content);
            string accessToken = jsonDoc.RootElement.GetProperty("accessToken").GetString();
            Assert.That(accessToken, Is.Not.Null.And.Not.Empty, "Access token is null or empty.");

            _client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(loginResponse.Data.AccessToken)
            });

        }
        // tear down
        [OneTimeTearDown]
        public void Dispose()
        {
            _client.Dispose();
        }
        [Test, Order(1)]
        public async Task CreateStoryWithRequeriedField_ShouldSucceed()
        {
            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(new StoryDTO
            {
                Title = "New test idea",
                Description = "Idea created by the API test.",
                Url = ""
            });
            //await client!.ExecuteAsync<ApiResponseDTO>(request);
            RestResponse<ApiResponseDTO> response = await _client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.StoryId, Is.Not.Null.And.Not.Empty);
            _storyId = response.Data.StoryId;

            Assert.That(response.Data.Msg, Is.EqualTo("Successfully created!"));
        }

        [Test, Order(2)]
        public async Task EditTheStory_SpoilerThatYouCreated()
        {
            Assert.That(_storyId, Is.Not.Null.And.Not.Empty);

            var request = new RestRequest($"/api/Story/Edit/{_storyId}", Method.Put);
            request.AddJsonBody(new StoryDTO
            {
                Title = "Edited test idea By VStudio",
                Description = "Edited description.",
                Url = ""
            });

            RestResponse<ApiResponseDTO> response =
                await _client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.Msg, Does.Contain("Successfully edited"));
        }
        [Test, Order(3)]
        public async Task GetAllStories_ShouldReturnNonEmptyList()
        {
            var request = new RestRequest("/api/Story/All", Method.Get);
            RestResponse<List<StoryDTO>> response = await _client.ExecuteAsync<List<StoryDTO>>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null.And.Not.Empty);
        }
        [Test, Order(4)] 
        public async Task DeleteTheStory_SpoilerThatYouCreated()
        {
            Assert.That(_storyId, Is.Not.Null.And.Not.Empty);
            var request = new RestRequest($"/api/Story/Delete/{_storyId}", Method.Delete);
            RestResponse<ApiResponseDTO> response = await _client.ExecuteAsync<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data!.Msg, Does.Contain("Deleted successfully!"));
        }
        [Test, Order(5)]
        public async Task TryToCreateAStorySpoiler_WithoutTheRequiredFields_ShouldFail()
        {
            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(new StoryDTO
            {  //2 of 3 Requried 
                Title = "",
                Description = "",
               
            });
            RestResponse<ApiResponseDTO> response = await _client.ExecuteAsync<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }
        [Test, Order(6)]
        public async Task EditANonExisting_StorySpoiler_ShouldNotFound()
        {
            var request = new RestRequest($"/api/Story/Edit/NonExistingStoryId", Method.Put);
            request.AddJsonBody(new StoryDTO
            {
                Title = "Edited test idea By VStudio",
                Description = "Edited description.",
                Url = ""
            });
            RestResponse<ApiResponseDTO> response =
                await _client.ExecuteAsync<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(response.Data!.Msg, Does.Contain("No spoilers..."));
        }
        [Test, Order(7)]
        public async Task DeleteANonExistingStorySpoiler_ShouldBeBadReqeust()
        {
            
            var request = new RestRequest($"/api/Story/Delete/5", Method.Delete);
            RestResponse<ApiResponseDTO> response = await _client.ExecuteAsync<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Data!.Msg, Does.Contain("Unable to delete this story spoiler!"));

        }

    }
}