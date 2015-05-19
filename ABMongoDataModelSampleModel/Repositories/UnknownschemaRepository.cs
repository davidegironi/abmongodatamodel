using AB.MongoData.Model;
using AB.MongoDataModelSample.Model.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AB.MongoDataModelSample.Model.Repositories
{
    public class UnknownschemaRepository : GenericMongoDataRepository<Unknownschema, ABMongoDataModelSampleModel>
    {
        public UnknownschemaRepository() : base() { }
    }
}
