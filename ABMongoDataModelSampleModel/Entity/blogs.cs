using AB.MongoData.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AB.MongoDataModelSample.Model.Entity
{
    public class blogs : GenericMongoEntity
    {
        public string title { get; set; }
        public string description { get; set; }
    }
}
