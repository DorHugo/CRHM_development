using System.Diagnostics;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Organization;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BurgerPanelUI_MVC.Controllers;

public class HomeController : Controller
{
    private readonly IOrganizationManager _organizationManager;
    private readonly IOptionManager _optionManager;
    private readonly IWebTextStorageManager _webTextStorageManager;
    private readonly IPanelManager _panelManager;
    public HomeController(IOrganizationManager organizationManager, IOptionManager optionManager, IWebTextStorageManager webTextStorageManager, IPanelManager panelManager)
    {
        _organizationManager = organizationManager;
        _optionManager = optionManager;
        _webTextStorageManager = webTextStorageManager;
        _panelManager = panelManager;
    }

    public IActionResult Index()
    {
        var webText = _webTextStorageManager.GetHomePageText();
        return View(webText);
    }
    
    public IActionResult Phase()
    {
        var webText = _webTextStorageManager.GetPhasePageText();
        return View(webText);
    }

    public ActionResult Questionnaire()
    {
        var questions = _organizationManager.GetOrganizationQuestionsWithOptions().GetAwaiter().GetResult();
        return View(questions.ToList());
    }

    public ViewResult ProjectPaginas()
    {
        var panels = _panelManager.GetFirs15PanelsWithOrganizationAndPhases();
        return View(panels);
    }
    
    public ActionResult ProjectPagina(Guid panelId)
    {
        var panel =   _panelManager.GetPanelForProjectPagina(panelId).GetAwaiter().GetResult();

        return View( panel);
    }
    
    public ViewResult Budget()
    {
        return View();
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