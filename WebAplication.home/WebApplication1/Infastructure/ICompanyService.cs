namespace WebApplication1.Infastructure;
using Entity;
public interface ICompanyService
{
    public string AddCompany(Company company);  
        public List<Company> GetCompanies();
 
    public string DeleteCompany(string name);
        public string UpdateCompany(Company company);

}