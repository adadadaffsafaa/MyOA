using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.DingTalk
{
    public interface ICostService
    {
        Task<string> GetEntryBusinessArrears(string entryBusinessId, string[] entryBusinessIdArray);
    }
}
