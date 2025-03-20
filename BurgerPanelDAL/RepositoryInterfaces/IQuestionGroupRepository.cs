using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IQuestionGroupRepository : IRepository<QuestionGroup>
{
    IEnumerable<QuestionGroup> ReadQuestionGroupsByRecruitmentId(Guid recruitmentId);
    QuestionGroup ReadQuestionGroupsByCode(string code);
    QuestionGroup ReadExtraQuestionFromRecruitmentId(Guid result);
    IEnumerable<Code> ReadAllQuestionGroupsWithCodes(string codes);
    IEnumerable<QuestionGroup> ReadAllQuestionGroupsWithQuestionAndOptions(string recruitmentGuid);
}