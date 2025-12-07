using Azure.Core;
using System.Data;

namespace WebApplication1.Interfacess
{
    public interface IUserManagement
    {
        Task<DataTable> AddMenu(int m_id,string menu_name, int parent_id,int priority,int status,int created_by,int spmode);
        Task<DataSet> SearchMenu(int m_id, string menu_name, int page_no, int page_size, int status, int spmode);

        Task<DataTable> AddRole(int r_id, string role_name, string description, int status, int created_by, int spmode);
        Task<DataSet> SearchRole(int r_id, string role_name, int page_no, int page_size, int status, int spmode);
        Task<DataTable> AddForm(int id,int menu_id,int sub_menu_id, string form_name,string from_url,int priority, int is_visible,
        string description, int status, int created_by, int spmode,string form_icon);
        Task<DataSet> SearchForm(int id, string form_name, int page_no, int page_size, int status, int spmode);

        Task<DataSet> SaveRole_vs_form(int id, string xml, int page_no, int page_size, int create_by, int spmode);
        Task<DataSet> SaveRole_vs_employee(int id, string xml, int page_no, int page_size, int create_by, int spmode);

        Task<DataSet> BindDropDown(int id, int spmode);

    }
}

