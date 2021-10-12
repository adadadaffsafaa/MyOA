using Nest;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Logging
{
    /// <summary>
    /// ElasticClient 扩展类
    /// </summary>
    public static class ElasticClientExtension
    {
        /// <summary>
        /// 创建索引
        /// </summary>
        /// <typeparam name="T">实体</typeparam>
        /// <param name="elasticClient">Elastic客户端</param>
        /// <param name="indexName">索引名称</param>
        /// <param name="numberOfShards">数据分片数，默认为5，有时候设置为3</param>
        /// <param name="numberOfReplicas">数据备份数，如果只有一台机器，设置为0</param>
        /// <returns></returns>
        public static bool CreateIndex<T>(this ElasticClient elasticClient, string indexName = "", int numberOfShards = 5, int numberOfReplicas = 1) where T : class
        {

            if (string.IsNullOrWhiteSpace(indexName))
            {
                indexName = typeof(T).Name;
            }

            if (elasticClient.Indices.Exists(indexName).Exists)
            {
                return false;
            }
            else
            {
                var indexState = new IndexState()
                {
                    Settings = new IndexSettings()
                    {
                        NumberOfReplicas = numberOfReplicas,
                        NumberOfShards = numberOfShards,
                    },
                };
                var response = elasticClient.Indices.Create(indexName, p => p.InitializeUsing(indexState).Map<T>(x => x.AutoMap()));
                return response.Acknowledged;
            }
        }

        /// <summary>
        /// 创建索引
        /// </summary>
        /// <typeparam name="T">实体</typeparam>
        /// <param name="elasticClient">Elastic客户端</param>
        /// <param name="indexName">索引名称</param>
        /// <param name="numberOfShards">数据分片数，默认为5，有时候设置为3</param>
        /// <param name="numberOfReplicas">数据备份数，如果只有一台机器，设置为0</param>
        /// <returns></returns>
        public static async Task<bool> CreateIndexAsync<T>(this ElasticClient elasticClient, string indexName = "", int numberOfShards = 5, int numberOfReplicas = 1) where T : class
        {

            if (string.IsNullOrWhiteSpace(indexName))
            {
                indexName = typeof(T).Name;
            }

            var index = await elasticClient.Indices.ExistsAsync(indexName);
            if (index.Exists)
            {
                return false;
            }
            else
            {
                var indexState = new IndexState()
                {
                    Settings = new IndexSettings()
                    {
                        NumberOfReplicas = numberOfReplicas,
                        NumberOfShards = numberOfShards,
                    },
                };
                var createResult = await elasticClient.Indices.CreateAsync(indexName, p => p.InitializeUsing(indexState).Map<T>(x => x.AutoMap()));
                return createResult.Acknowledged;
            }
        }
    }
}
