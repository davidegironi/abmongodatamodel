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
    public class Unknownschema : IGenericMongoEntity
    {
        public string field1 { get; set; }
        public string field2 { get; set; }
        public DateTime field3 { get; set; }
        public int field4 { get; set; }

        [BsonId]
        public ObjectId _id { get; set; }
        public string _idToString { get { return _id.ToString(); } set { } }
    }
}
