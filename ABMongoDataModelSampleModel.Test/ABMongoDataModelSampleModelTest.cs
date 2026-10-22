using AB.MongoDataModelSample.Model.Entity;
using MongoDB.Bson;
using MongoDB.Driver;
using NUnit.Framework;
using System;
using System.Configuration;
using System.Linq;

namespace AB.MongoDataModelSample.Model.Test
{
    [TestFixture]
    public class ABMongoDataModelSampleModelTest
    {
        private ABMongoDataModelSampleModel samplemodel = null;

        public ABMongoDataModelSampleModelTest()
        {
            samplemodel = new ABMongoDataModelSampleModel(GetMongoConnectionString());
        }

        private static string GetMongoConnectionString()
        {
            string configurationPath = typeof(ABMongoDataModelSampleModelTest).Assembly.Location + ".config";
            var fileMap = new ExeConfigurationFileMap { ExeConfigFilename = configurationPath };
            var configuration = ConfigurationManager.OpenMappedExeConfiguration(fileMap, ConfigurationUserLevel.None);
            var setting = configuration.AppSettings.Settings["abmongodatamodeltestConnectionString"];

            if (setting == null || String.IsNullOrWhiteSpace(setting.Value))
                throw new InvalidOperationException("The MongoDB test connection string is missing from " + configurationPath);

            return setting.Value;
        }

        public void ClearData()
        {
            Blogs _blog = null;

            samplemodel.Database.DropCollection(samplemodel.Blogs.Collection.CollectionNamespace.CollectionName);
            samplemodel.Database.DropCollection(samplemodel.Posts.Collection.CollectionNamespace.CollectionName);

            var indexKeys = Builders<Blogs>.IndexKeys.Ascending(blog => blog.title);
            var indexOptions = new CreateIndexOptions { Unique = true };
            samplemodel.Blogs.Collection.Indexes.CreateOne(new CreateIndexModel<Blogs>(indexKeys, indexOptions));

            _blog = new Blogs()
            {
                title = "Blog1",
                description = "test description"
            };
            samplemodel.Blogs.Add(_blog);
        }

        [Test]
        public void TestBasic()
        {
            ClearData();

            //add a debug point here and profile using SQL Server profiler to look what's happens under the hood (i.e. looks at the SQL queries)

            //insert profile
            //db.system.profile.find({ op: 'insert', ns : 'tst_abmongodatamodeltest.Posts' }).sort({$ts:-1})
            //update profile
            //db.system.profile.find({ op: 'update', ns : 'tst_abmongodatamodeltest.Posts' }).sort({$ts:-1})
            //remove profile
            //db.system.profile.find({ op: 'remove', ns : 'tst_abmongodatamodeltest.Posts' }).sort({$ts:-1})
            //list profile
            //db.system.profile.find({ op: 'query', ns : 'tst_abmongodatamodeltest.Posts' }).sort({$ts:-1})
            //count profile
            //db.system.profile.find({ op: 'command', ns : 'tst_abmongodatamodeltest.$cmd', 'command.count': { $exists: true } }).sort({$ts:-1})
            Posts _post1 = new Posts();
            _post1.blogs_id = samplemodel.Blogs.FindOne(a => a.title == "Blog1")._idToString;
            _post1.title = "Post1";
            _post1.text = "test text 1";
            _post1.username = "username 010";
            _post1.email = "username@email.com";
            samplemodel.Posts.Add(_post1);
            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(1));

            Posts _post2 = new Posts();
            _post2.blogs_id = samplemodel.Blogs.FindOne(a => a.title == "Blog1")._idToString;
            _post2.title = "Post2";
            _post2.text = "test text 2";
            _post2.username = "username 001";
            _post2.email = "username@email.com";
            samplemodel.Posts.Add(_post2);
            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(2));

            Posts _post3 = new Posts();
            _post3.blogs_id = samplemodel.Blogs.FindOne(a => a.title == "Blog1")._idToString;
            _post3.title = "Post3";
            _post3.text = "test text 3";
            _post3.username = "username 002";
            _post3.email = "username@email.com";
            samplemodel.Posts.Add(_post3);
            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(3));

            samplemodel.Posts.Remove(_post3);
            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(2));

            _post3 = new Posts();
            _post3.blogs_id = samplemodel.Blogs.FindOne(a => a.title == "Blog1")._idToString;
            _post3.title = "Post3";
            _post3.text = "test text 3";
            _post3.username = "username 002";
            _post3.email = "username@email.com";
            samplemodel.Posts.Add(_post3);
            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(3));

            _post1.title = "Post2";
            samplemodel.Posts.Update(_post1);
            Assert.That(samplemodel.Posts.List(samplemodel.Posts.OrderBy(r => r.title).ThenByDescending(r => r.username)).FirstOrDefault().username, Is.EqualTo("username 010"));
            Assert.That(samplemodel.Posts.List(samplemodel.Posts.OrderBy(r => r.title).ThenBy(r => r.username)).FirstOrDefault().username, Is.EqualTo("username 001"));
            Assert.That(samplemodel.Posts.List(samplemodel.Posts.OrderByDescending(r => r.title).ThenBy(r => r.username)).FirstOrDefault().username, Is.EqualTo("username 002"));

            Assert.That(samplemodel.Posts.List(r => r.title.StartsWith("Po"), samplemodel.Posts.OrderBy(r => r.title).ThenByDescending(r => r.username)).FirstOrDefault().username, Is.EqualTo("username 010"));
            Assert.That(samplemodel.Posts.List(r => r.title.StartsWith("Po"), samplemodel.Posts.OrderBy(r => r.title).ThenBy(r => r.username)).FirstOrDefault().username, Is.EqualTo("username 001"));
            Assert.That(samplemodel.Posts.List(r => r.title.StartsWith("Po"), samplemodel.Posts.OrderByDescending(r => r.title).ThenBy(r => r.username)).FirstOrDefault().username, Is.EqualTo("username 002"));

            Assert.That(samplemodel.Posts.FindOne(samplemodel.Posts.OrderBy(r => r.title).ThenByDescending(r => r.username)).username, Is.EqualTo("username 010"));
            Assert.That(samplemodel.Posts.FindOne(samplemodel.Posts.OrderBy(r => r.title).ThenBy(r => r.username)).username, Is.EqualTo("username 001"));
            Assert.That(samplemodel.Posts.FindOne(samplemodel.Posts.OrderByDescending(r => r.title).ThenBy(r => r.username)).username, Is.EqualTo("username 002"));

            Assert.That(samplemodel.Posts.FindOne(r => r.title.StartsWith("Po"), samplemodel.Posts.OrderBy(r => r.title).ThenByDescending(r => r.username)).username, Is.EqualTo("username 010"));
            Assert.That(samplemodel.Posts.FindOne(r => r.title.StartsWith("Po"), samplemodel.Posts.OrderBy(r => r.title).ThenBy(r => r.username)).username, Is.EqualTo("username 001"));
            Assert.That(samplemodel.Posts.FindOne(r => r.title.StartsWith("Po"), samplemodel.Posts.OrderByDescending(r => r.title).ThenBy(r => r.username)).username, Is.EqualTo("username 002"));

            _post1.title = "Post1";
            samplemodel.Posts.Update(_post1);

            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(3));
            Assert.That(samplemodel.Posts.Count(r => r.title == "Post1"), Is.EqualTo(1));

            Assert.That(samplemodel.Posts.FindOne(r => r._idToString == _post2._idToString).title, Is.EqualTo("Post2"));
            _post2.title = "Post4";
            samplemodel.Posts.Update(_post2);
            Assert.That(samplemodel.Posts.FindOne(r => r._idToString == _post2._idToString).title, Is.EqualTo("Post4"));
            _post2.title = "Post2";
            samplemodel.Posts.Update(_post2);
            Assert.That(samplemodel.Posts.FindOne(r => r._idToString == _post2._idToString).title, Is.EqualTo("Post2"));

            Assert.That(samplemodel.Posts.Any(r => r._idToString == _post2._idToString), Is.EqualTo(true));
            Assert.That(samplemodel.Posts.Any(r => r._idToString == "-1"), Is.EqualTo(false));
        }

        [Test]
        public void Test1()
        {
            ClearData();

            Posts _post = null;

            //add post
            _post = new Posts();
            Assert.That(samplemodel.Posts.CanAdd(_post), Is.EqualTo(false));

            _post.blogs_id = samplemodel.Blogs.FindOne(a => a.title == "Blog1")._idToString;
            _post.title = "Post1";
            _post.text = "test text 1";
            _post.username = "username";
            _post.email = "username@email.com";

            _post.title = "Post1<";
            Assert.That(samplemodel.Posts.CanAdd(_post), Is.EqualTo(false));

            _post.title = "Post1";
            Assert.That(samplemodel.Posts.CanAdd(_post), Is.EqualTo(true));
            samplemodel.Posts.Add(_post);

            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(1));

            //edit post1
            _post = samplemodel.Posts.FindOne(a => a.title == "Post1");
            _post.blogs_id = samplemodel.Blogs.FindOne(a => a.title == "Blog1")._idToString;
            _post.title = "Post1";
            _post.text = "test text 2";
            _post.username = "username";
            _post.email = "username@email.com";
            samplemodel.Posts.Update(_post);

            Assert.That(samplemodel.Posts.FindOne(a => a.title == "Post1").text, Is.EqualTo("test text 2"));

            //edit post1
            _post = samplemodel.Posts.FindOne(a => a.title == "Post1");
            _post.blogs_id = samplemodel.Blogs.FindOne(a => a.title == "Blog1")._idToString;
            _post.title = "Post1";
            _post.text = "test text 3";
            _post.username = "username";
            _post.email = "username@email.com";

            Assert.That(samplemodel.Posts.FindOne(a => a.title == "Post1").text, Is.Not.EqualTo("test text 3"));

            samplemodel.Posts.Update(_post);

            Assert.That(samplemodel.Posts.FindOne(a => a.title == "Post1").text, Is.EqualTo("test text 3"));

            samplemodel.Posts.Remove(_post);

            Assert.That(samplemodel.Posts.Count(a => a._idToString == _post._idToString), Is.EqualTo(0));
        }

        [Test]
        public void TestExceptionFree1()
        {
            ClearData();

            string[] errors = null;
            string exceptionTrace = null;

            Blogs _blog = null;

            //add post
            _blog = new Blogs()
            {
                title = "Blog1",
                description = "test description"
            };
            Assert.That(samplemodel.Blogs.Add(ref errors, ref exceptionTrace, _blog), Is.EqualTo(false));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.That(!String.IsNullOrEmpty(exceptionTrace), Is.EqualTo(true));

            _blog.title = "Blog2";
            Assert.That(samplemodel.Blogs.Add(ref errors, ref exceptionTrace, _blog), Is.EqualTo(true));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.That(String.IsNullOrEmpty(exceptionTrace), Is.EqualTo(true));

            //edit post1
            _blog = samplemodel.Blogs.FindOne(a => a.title == "Blog1");
            _blog.title = "Blog2";
            Assert.That(samplemodel.Blogs.Update(ref errors, ref exceptionTrace, _blog), Is.EqualTo(false));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.That(!String.IsNullOrEmpty(exceptionTrace), Is.EqualTo(true));

            _blog = samplemodel.Blogs.FindOne(a => a.title == "Blog1");
            _blog.title = "Blog3";
            Assert.That(samplemodel.Blogs.Update(ref errors, ref exceptionTrace, _blog), Is.EqualTo(true));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.That(String.IsNullOrEmpty(exceptionTrace), Is.EqualTo(true));
        }

        [Test]
        public void TestListLoadOnlyValidElements()
        {
            ClearData();

            Assert.That(samplemodel.Blogs.Count(), Is.EqualTo(1));

            BsonDocument wrongblog = new BsonDocument();
            wrongblog.Add("title", "Blog2w");
            wrongblog.Add("description", "description");
            wrongblog.Add("additionalfield", "xxx");
            samplemodel.Blogs.CollectionBson.InsertOne(wrongblog);

            samplemodel.Blogs.LoadAllDocumentsOnSchemaError = true;

            Assert.That(samplemodel.Blogs.Count(), Is.EqualTo(2)); //count documents even if they can not be converted

            Assert.That(samplemodel.Blogs.List().Count(), Is.EqualTo(1)); //count only documents that can be converted

            Assert.That(samplemodel.Blogs.Count(r => r.title == "Blog1"), Is.EqualTo(1));
            Assert.That(samplemodel.Blogs.Count(r => r.title == "Blog2w"), Is.EqualTo(1)); //count documents even if they can not be converted

            Assert.That(samplemodel.Blogs.Find(samplemodel.Blogs.FindOne(r => r.title == "Blog1")._idToString), Is.Not.EqualTo(null));
            Assert.That(samplemodel.Blogs.Find(wrongblog.GetElement("_id").Value.ToString()), Is.EqualTo(null));

            Assert.That(samplemodel.Blogs.List(Builders<Blogs>.Filter.Eq(o => o._id, samplemodel.Blogs.FindOne(r => r.title == "Blog1")._id)).Count, Is.EqualTo(1));
            Assert.That(samplemodel.Blogs.List(Builders<Blogs>.Filter.Eq(o => o._id, wrongblog.GetElement("_id").Value.AsObjectId)).Count, Is.EqualTo(0));
        }
    }
}
