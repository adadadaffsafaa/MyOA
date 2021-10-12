using log4net;
using JC.Core.Data.Entity.logging;
using JC.Core.Interfaces.Logging;
using JC.Core.Services.AppServices.Logging;
using Nest;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Web.Tasks
{
    public static class AsyncAddDataLogElastic
    {
        public static async Task AddDataLogToElastic(string indexName, DataLogElastic dle, IEsClientProvider esClientProvider, ILog log)
        {
            List<DataLogElastic> dleEntities = new List<DataLogElastic>();
            dleEntities.Add(dle);
            var client = esClientProvider.GetClient(indexName);
            if (!client.Indices.Exists(indexName).Exists)
            {
                client.CreateIndex<DataLogElastic>(indexName);
            }
            await client.IndexManyAsync<DataLogElastic>(dleEntities).ConfigureAwait(false);
        }
    }
}
