using AB.MongoData.Model;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AB.MongoDataModelSample.Model.Entity
{
    public class Posts : IGenericMongoEntity
    {
        public string blogs_id { get; set; }

        public string title { get; set; }
        public string text { get; set; }
        public string username { get; set; }
        public string email { get; set; }

        [BsonId]
        public ObjectId _id { get; set; }
        public string _idToString { get { return _id.ToString(); } set { } }
    }
}
