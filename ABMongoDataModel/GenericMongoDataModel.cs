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
        public IMongoDatabase Database { get; private set; }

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
            string databaseName = MongoUrl.Create(mongoConnectionString).DatabaseName;
            Database = (new MongoClient(mongoConnectionString)).GetDatabase(databaseName);
            _baseModel = this;

            // instantiate Repositories
            foreach (PropertyInfo prop in this.GetType().GetProperties())
            {
                if (IsRepositoryType(prop.PropertyType))
                {
                    var instance = Activator.CreateInstance(prop.PropertyType);
                    prop.SetValue(this, instance, null);

                    object[] initializeParameters = new object[] { Database, _baseModel };
                    MethodInfo initialize = prop.PropertyType.GetMethod("Initialize", new Type[] { typeof(IMongoDatabase), typeof(object) });
                    initialize.Invoke(prop.GetValue(this, null), initializeParameters);
                }
            }
        }

        /// <summary>
        /// Check if is a repository type
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static bool IsRepositoryType(Type type)
        {
            while (type != null)
            {
                if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(GenericMongoDataRepository<,>))
                    return true;

                type = type.BaseType;
            }

            return false;
        }
    }
}
