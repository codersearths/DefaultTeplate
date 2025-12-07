using WebApplication1.Interfacess;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class AuthorizedStringService: IAuthorizedString
    {
        private readonly DatabaseContext _context;

        public AuthorizedStringService(DatabaseContext context)
        {
            _context = context;
        }

        public bool IsUserValid(string username)
        {
            if (string.IsNullOrEmpty(username)) return false;

            return _context.Database.SqlQueryRaw<bool>("[dbo].[USP_COMMONQUERY] @MODE, @REGNO, @USERNAME",
                new SqlParameter("@MODE", 1),
                new SqlParameter("@REGNO", Convert.ToInt32(0)),
                new SqlParameter("@USERNAME", username)
            ).AsEnumerable().FirstOrDefault();
        }
    }
}
