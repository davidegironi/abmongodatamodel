#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using System;

namespace AB.MongoData.Model
{
    public partial class GenericMongoDataRepository<T, M> : IGenericMongoDataRepository<T, M>
        where T : IGenericMongoEntity
        where M : class
    {
        /// <summary>
        /// Find an item by id
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_id"></param>
        /// <returns></returns>
        public T Find(string _id)
        {
            try
            {
                return Collection.FindOneByIdAs<T>(new ObjectId(_id));
            }
            catch
            {
                BsonDocument doc = CollectionBson.FindOneById(new ObjectId(_id));
                try
                {
                    return BsonSerializer.Deserialize<T>(doc);
                }
                catch (FormatException) { }

                return default(T);
            }
        }

        /// <summary>
        /// Find an item by id, if any exception raised build the exception string
        /// </summary>
        /// <param name="_id"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public T Find(string _id, ref string exceptionTrace)
        {
            try
            {
                return Find(_id);
            }
            catch (Exception ex)
            {
                //build string for exception raised during context commit
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return default(T);
        }
    }
}
