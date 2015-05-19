using AB.MongoData.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AB.MongoDataModelSample.Model.Entity
{
    public class Unknownschema : GenericMongoEntity
    {
        public string field1 { get; set; }
        public string field2 { get; set; }
        public DateTime field3 { get; set; }
        public int field4 { get; set; }
    }
}
