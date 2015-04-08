#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Bson;

namespace AB.MongoData.Model
{
    public interface IGenericMongoEntity
    {
        ObjectId _id { get; set; }
        string _idToString { get; set; }
    }
}
