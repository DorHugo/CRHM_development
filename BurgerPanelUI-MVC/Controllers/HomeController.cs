using System.Diagnostics;
using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelBL.ProvinciesInCijfersApi;
using BurgerPanelDomain.Organization;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BurgerPanelUI_MVC.Controllers;

public class HomeController : Controller
{
    private readonly IOrganizationManager _organizationManager;
    private readonly IQuestionManager _questionManager;
    private readonly IOptionManager _optionManager;
    private readonly IProvincieInCijfersApiClient _provincieInCijfersApiClient;
    public HomeController(IOrganizationManager organizationManager, IQuestionManager questionManager, IOptionManager optionManager, IProvincieInCijfersApiClient provincieInCijfersApiClient)
    {
        _organizationManager = organizationManager;
        _questionManager = questionManager;
        _optionManager = optionManager;
        _provincieInCijfersApiClient = provincieInCijfersApiClient;
    }

    public IActionResult Index()
    {
        var random = _provincieInCijfersApiClient.GetGemeentes().GetAwaiter().GetResult();
        return View();
    }

    public ActionResult Questionnaire()
    {
        var questions = _organizationManager.GetOrganizationQuestionsWithOptions().GetAwaiter().GetResult();
        return View(questions.ToList());
    }
    
    [HttpPost]
    public IActionResult Results([Bind]QuestionnaireViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            var questions = _organizationManager.GetOrganizationQuestionsWithOptions().GetAwaiter().GetResult();
            return View("Questionnaire", questions.ToList());
        }
        
        var questionnaireAnswers = new List<OrganizationAnswerQuestion>();
        foreach (var questions in viewModel.Questions)
        {
            var question =  _organizationManager.GetOrganizationQuestionByGuidAsync(questions.QuestionId).GetAwaiter().GetResult();
            var option =  _optionManager.GetOrganizationOptionByGuid(questions.SelectedOptionId).GetAwaiter().GetResult();
            questionnaireAnswers.Add(new OrganizationAnswerQuestion
            {
                Question = question,
                Option = option
            });
        }
        
        int totalScore = (int)questionnaireAnswers
            .Where(a => a.Option != null)
            .Sum(a => a.Option.Weight);

        string recommendation;
        string recommendationClass;

        if (totalScore <= 13)
        {
            recommendation = "Een burgerpanel is minder geschikt";
            recommendationClass = "danger";
        }
        else if (totalScore <= 19)
        {
            recommendation = "Een burgerpanel kan mits een aantal knelpunten";
            recommendationClass = "warning";
        }
        else
        {
            recommendation = "Een burgerpanel is zeer geschikt";
            recommendationClass = "success";
        }

        var resultsViewModel = new ResultsViewModel
        {
            TotalScore = totalScore,
            Recommendation = recommendation,
            RecommendationClass = recommendationClass,
            AnsweredQuestions = questionnaireAnswers
                .Where(a => a.Option != null)
                .Select(a => new AnsweredQuestionViewModel
                {
                    QuestionText = a.Question.QuestionText,
                    SelectedOptionText = a.Option.OptionText,
                    Weight = (int)a.Option.Weight
                })
                .ToList(),
            Questions = viewModel.Questions
        };
        TempData["ResultsData"] = JsonConvert.SerializeObject(resultsViewModel);

        return View(resultsViewModel);
    }

    [HttpGet]
    public IActionResult Results()
    {
        if (TempData["ResultsData"] is string serializedData)
        {
            var model = JsonConvert.DeserializeObject<ResultsViewModel>(serializedData);
            TempData["ResultsData"] = serializedData; 
            return View(model);
        }
        return RedirectToAction("Questionnaire");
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