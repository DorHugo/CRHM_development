using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryImplementations;

public class PanelRepository : BaseRepository<PanelClass>, IPanelRepository
{
    public PanelRepository(BurgerPanelDbContext context) : base(context)
    {
    }

    public PanelClass ReadByName(string test)
    {
        return _context.Panels.Where(p => p.Topic == test).SingleOrDefault();
    }

    public void AddNewPanelParticipant(PanelParticipant panelParticipant)
    {
          _context.PanelParticipants.Add(panelParticipant);
          _context.SaveChanges();
          
    }

    public IEnumerable<PanelClass> ReadPanelsFromOrganizationId(Guid organizationId)
    {
        return _context.Panels.Where(panel => panel.Organization.OrganizationId == organizationId).ToList();
    }


    

    public IEnumerable<Document> ReadDocumentsFromPanel(Guid panelId)
    {
        return _context.Documents.Where(p => p.PanelId == panelId && p.Title!="ProjectPagina").ToList();
    }

    public Document ReadProjectPaginaDocumentFromPanelId(Guid panelId)
    {
        return _context.Documents.Where(p => p.PanelId == panelId && p.Title=="ProjectPagina").SingleOrDefault();
    }
}