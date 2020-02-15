using Entities.Sale;
using System.Threading.Tasks;

namespace Services.BS.Faragostar
{
    public interface IImportFaragostar
    {
       Task<int> ImportFaragostarSalinvch(InvoiceH invoiceH);
    }
}