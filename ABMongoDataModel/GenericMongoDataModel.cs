#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Driver;
using System;
using System.Reflection;

namespace AB.MongoData.Model
{
    public class GenericMongoDataModel
    {
        /// <summary>
        /// Get or Set database
        /// </summary>
        public MongoDatabase Database { get; private set; }
        
        /// <summary>
        /// Reference to the model
        /// </summary>
        protected object _baseModel = null;

        /// <summary>
        /// Initialize the Model
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        #pragma warning disable
        public void Initialize(string mongoConnectionString)
        {
            // initialize Properties
            MongoServer mongoServer = (new MongoClient(mongoConnectionString)).GetServer();
            string databaseName = MongoUrl.Create(mongoConnectionString).DatabaseName;
            Database = mongoServer.GetDatabase(databaseName);
            _baseModel = this;

            // instantiate Repositories
            foreach (PropertyInfo prop in this.GetType().GetProperties())
            {
                if (prop.PropertyType.BaseType.Name.ToString().StartsWith("GenericMongoDataRepository"))
                {
                    var instance = Activator.CreateInstance(prop.PropertyType);
                    prop.SetValue(this, instance, null);

                    object[] initializeParameters = new object[] { Database, _baseModel };
                    MethodInfo initialize = prop.PropertyType.GetMethod("Initialize", new Type[] { typeof(MongoDatabase), typeof(object) });
                    initialize.Invoke(prop.GetValue(this, null), initializeParameters);
                }
            }
        }
    }
}
