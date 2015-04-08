#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Bson;
using System.Collections.Generic;

namespace AB.MongoData.Model
{
    public interface IGenericMongoDataDRepository<M>
        where M : class
    {
        IList<BsonDocument> List();
        BsonDocument Find(string _id);
        void Add(BsonDocument item);
        bool Add(ref string[] errors, ref string exceptionTrace, BsonDocument item);
        void Update(BsonDocument item);
        bool Update(ref string[] errors, ref string stringexceptionTrace, BsonDocument item);
        void Remove(BsonDocument item);
        bool Remove(ref string[] errors, ref string exceptionTrace, BsonDocument item);
        bool CanAdd(ref string[] errors, BsonDocument item);
        bool CanAdd(BsonDocument items);
        bool CanUpdate(ref string[] errors, BsonDocument item);
        bool CanUpdate(BsonDocument item);
        bool CanRemove(bool checkForeingKeys, ref string[] errors, BsonDocument item);
        bool CanRemove(bool checkForeingKeys, BsonDocument item);
        bool CanRemove(ref string[] errors, BsonDocument item);
        bool CanRemove(BsonDocument items);
    }
}
