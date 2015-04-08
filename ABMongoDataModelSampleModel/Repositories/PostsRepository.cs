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
    public class PostsRepository : GenericMongoDataRepository<posts, ABMongoDataModelSampleModel>
    {
        public PostsRepository() : base() { }

        public override bool CanAdd(ref string[] errors, posts item)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, item);
            if (!ret)
                return ret;

            //to not check external blogs_id key to throw exception
            try
            {
                if (!Regex.Match(item.title, @"^[a-zA-Z0-9_\.'-]*$", RegexOptions.IgnoreCase).Success
                    ||
                    (item.title.Length < 1 || item.title.Length > 128)
                )
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Post title may contain letters (a-z, A-Z), numbers (0-9), dashes (-), underscores (_) and periods (.). It should be 1 to 128 lenght." }).ToArray();
                }
            }
            catch
            {
                ret = false;
                errors = errors.Concat(new string[] { "Post title could not be empty." }).ToArray();
            }

            if (ret)
            {
                if (List(r => r.title == item.title).Count() > 0)
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Post already inserted." }).ToArray();
                }
            }

            return ret;
        }
    }
}
