#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AB.MongoData.Model
{
    public class GenericMongoEntity : IGenericMongoEntity
    {
        [BsonId]
        public ObjectId _id { get; set; }
        public string _idToString { get { return _id.ToString(); } set { } }
    }
}
