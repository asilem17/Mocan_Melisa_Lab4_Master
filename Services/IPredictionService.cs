using Mocan_Melisa_Lab4_Master.Models;
using System.Threading.Tasks;

namespace Mocan_Melisa_Lab4_Master.Services
{
    public interface IPredictionService
    {
        Task<string> PredictAsync(PredictionHistory input);
    }
}
