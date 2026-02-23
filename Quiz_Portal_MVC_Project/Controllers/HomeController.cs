using Microsoft.AspNetCore.Mvc;
using Quiz_Portal_MVC_Project.Models;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace Quiz_Portal_MVC_Project.Controllers
{

    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public HomeController(IHttpClientFactory factory)
        {
            _httpClientFactory=factory;
        }
      
        public async Task <IActionResult> Index()
        {
            var client=_httpClientFactory.CreateClient("BaseUrl");

            var response=await client.GetAsync("quiz");

            var json=await response.Content.ReadAsStringAsync();

            var quizzes = JsonSerializer.Deserialize<List<QuizViewModel>>(json,
                new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive=true
            });

            return View(quizzes);
        }
        public async Task<IActionResult> Details(int quizId, int page = 1)
        {
            var client = _httpClientFactory.CreateClient("BaseUrl");

            var response = await client.GetAsync($"quiz/{quizId}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();

            var quiz = JsonSerializer.Deserialize<QuizAttempViewModel>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (quiz == null || quiz.Questions == null)
                return NotFound();

            quiz.QuestionList = JsonSerializer.Deserialize<List<QuestionDto>>(quiz.Questions);

            //int pageSize = 3;
            //int totalRecords = quiz.Questions.Count;

            //quiz.Questions = quiz.Questions
            //    .Skip((page - 1) * pageSize)
            //    .Take(pageSize)
            //    .ToList();

            //ViewBag.CurrentPage = page;
            //ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            //ViewBag.QuizId = quizId;

            return View(quiz);
        }
        [HttpPost]
        public async Task<IActionResult> Submit(int quizId, List<UserAnswerDto> answers)
        {
            if (answers == null || answers.Count == 0)
                return Content("❌ Answers not received");

            var client = _httpClientFactory.CreateClient("BaseUrl");

            var json = JsonSerializer.Serialize(answers);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(
                $"QuizAttempt/{quizId}", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return Content(error);
            }

            var resultJson = await response.Content.ReadAsStringAsync();
            var apiResult = JsonSerializer.Deserialize<JsonElement>(resultJson);

            int score = apiResult.GetProperty("score").GetInt32();

            var quizResponse = await client.GetAsync($"quiz/{quizId}");
            var quizJson = await quizResponse.Content.ReadAsStringAsync();

            var quiz = JsonSerializer.Deserialize<QuizAttempViewModel>(
                quizJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var percentage = Math.Round((double)score / quiz.TotalMarks * 100, 2);

            return View("Result", new QuizResultViewModel
            {
                QuizTitle = quiz.Title,
                Score = score,
                TotalMarks = quiz.TotalMarks,
                Percentage = percentage,
                Status = percentage >= 60 ? "PASS" : "FAIL"
            });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
