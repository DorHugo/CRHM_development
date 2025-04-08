using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IOrganizationManager : IManager<OrganizationClass>
{
    OrganizationClass GetFirstOrganization();
    void AddDocumentToPanel(Document document, PanelClass panel);
    IEnumerable<Document> GetAllDocuments();
    Document GetDocumentById(Guid documentId);
    void DeleteDocumentById(Guid documentId);
}