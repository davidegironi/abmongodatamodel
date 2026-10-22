#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System;

namespace AB.MongoData.Model
{
    public partial class GenericMongoDataRepository<T, M> : IGenericMongoDataRepository<T, M>
        where T : IGenericMongoEntity
        where M : class
    {
        /// <summary>
        /// Get or set collection
        /// </summary>
        public IMongoCollection<T> Collection { get; private set; }

        /// <summary>
        /// Get or set collection generalized
        /// </summary>
        public IMongoCollection<BsonDocument> CollectionBson { get; private set; }

        /// <summary>
        /// Get or set collection name
        /// </summary>
        public string CollectionName { get; private set; }

        /// <summary>
        /// Get or Set caller of this class
        /// </summary>
        protected internal M BaseModel { get; private set; }

        /// <summary>
        /// Load all documents on schema error
        /// </summary>
        public bool LoadAllDocumentsOnSchemaError { get; set; }

        /// <summary>
        /// Emit an exception if a schema error exists
        /// </summary>
        public bool EmitExceptionIfSchemaError { get; set; }

        /// <summary>
        /// Exception String Builder max depth
        /// </summary>
        private const int ExceptionStringBuilderMaxDepth = 10;

        /// <summary>
        /// Instantiate the data repository, you must call the Initialize method
        /// </summary>
        public GenericMongoDataRepository()
        { }

        /// <summary>
        /// Instantiate the data repository, you must call the Initialize method
        /// </summary>
        /// <param name="collectionName"></param>
        public GenericMongoDataRepository(string collectionName)
        {
            this.CollectionName = collectionName;
        }

        /// <summary>
        /// Initialize the repository
        /// </summary>
        /// <param name="database"></param>
        /// <param name="baseModel"></param>
        public void Initialize(IMongoDatabase database, object baseModel)
        {
            if (String.IsNullOrEmpty(CollectionName))
                CollectionName = typeof(T).Name;
            Collection = database.GetCollection<T>(CollectionName);
            CollectionBson = database.GetCollection<BsonDocument>(CollectionName);
            BaseModel = baseModel as M;

            LoadAllDocumentsOnSchemaError = false;
            EmitExceptionIfSchemaError = false;
        }

        /// <summary>
        /// Render an entity filter for use with a BSON document collection
        /// </summary>
        protected BsonDocument RenderFilter(FilterDefinition<T> filter)
        {
            return filter.Render(new RenderArgs<T>(BsonSerializer.SerializerRegistry.GetSerializer<T>(), BsonSerializer.SerializerRegistry));
        }

        /// <summary>
        /// Build the exception string
        /// </summary>
        /// <param name="s"></param>
        /// <param name="depth"></param>
        /// <param name="ex"></param>
        protected void GetExceptionString(ref string s, int depth, Exception ex)
        {
            if (ex == null)
            {
                s += "EXCEPTIONERR   : No Exception found." + Environment.NewLine;
            }
            else
            {
                if (depth < ExceptionStringBuilderMaxDepth)
                {
                    if (depth > 0)
                    {
                        s += "INNEREXCEPTION   " + depth + Environment.NewLine;
                    }
                    s += "MESSAGE        : " + ex.Message + Environment.NewLine;
                    s += "SOURCE         : " + ex.Source + Environment.NewLine;
                    s += "TARGETSITE     : " + ex.TargetSite + Environment.NewLine;
                    s += "STACKTRACE     : " + Environment.NewLine + ex.StackTrace.ToString() + Environment.NewLine;
                    if (ex.InnerException != null)
                    {
                        s += "-------------------------------------------------------" + Environment.NewLine;
                        s += Environment.NewLine;
                        depth++;
                        try
                        {
                            GetExceptionString(ref s, depth, ex.InnerException);
                        }
                        catch
                        {
                            s += "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }
                }
            }
        }
    }
}
