using AB.MongoDataModelSample.Model.Entity;
using MongoDB.Bson;
using MongoDB.Driver.Builders;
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
            samplemodel = new ABMongoDataModelSampleModel(ConfigurationManager.AppSettings["abmongodatamodeltestConnectionString"]);
        }

        public void ClearData()
        {
            Blogs _blog = null;

            samplemodel.Blogs.Collection.Drop();
            samplemodel.Posts.Collection.Drop();

            IndexKeysBuilder indexKeysBuilder = IndexKeys.Ascending("title");
            IndexOptionsBuilder indexOptionsBuilder = IndexOptions.SetUnique(true).SetDropDups(true);
            samplemodel.Blogs.Collection.CreateIndex(indexKeysBuilder, indexOptionsBuilder);

            _blog = new Blogs()
            {
                title = "Blog1",
                description = "test description"
            };
            samplemodel.Blogs.Add(_blog);
        }

        [Test]
        public void TestProfile()
        {
            ClearData();

            Posts _post = new Posts();
            _post.blogs_id = samplemodel.Blogs.List(a => a.title == "Blog1").FirstOrDefault()._idToString;
            _post.title = "Post1";
            _post.text = "test text 1";
            _post.username = "username";
            _post.email = "username@email.com";

            //add a debug point here
            //disable profile: db.setProfilingLevel(0)
            //clean old profiled: db.system.profile.drop()
            //enable profile: db.setProfilingLevel(2)
            //profile search query: db.system.profile.find({ op: 'insert', ns : 'tst_abmongodatamodeltest.Posts' }).sort({$ts:-1})
            samplemodel.Posts.Add(_post);
            //profile search query: db.system.profile.find({ op: 'query', ns : 'tst_abmongodatamodeltest.Posts', 'execStats.type': { $exists: true, $eq : 'COLLSCAN'} }).sort({$ts:-1})
            Assert.That(samplemodel.Posts.List().Count, Is.EqualTo(1));
            Assert.That(samplemodel.Posts.List(a => a.title == "Post1" || a.title == "asd").Count, Is.EqualTo(1));
            //profile search query: db.system.profile.find({ op: 'query', ns : 'tst_abmongodatamodeltest.Posts' }).sort({$ts:-1})
            Assert.That(samplemodel.Posts.Find(_post._idToString), Is.Not.EqualTo(null));
            //profile search query: db.system.profile.find({ op: 'command', ns : 'tst_abmongodatamodeltest.$cmd', 'command.count': { $exists: true } }).sort({$ts:-1})
            Assert.That(samplemodel.Posts.Count(), Is.EqualTo(1));
            Assert.That(samplemodel.Posts.Count(a => a.title == "Post1"), Is.EqualTo(1));
            //profile search query: db.system.profile.find({ op: 'query', ns : 'tst_abmongodatamodeltest.Posts', 'execStats.type': { $exists: true, $eq : 'LIMIT'} }).sort({$ts:-1})
            Assert.That(samplemodel.Posts.FindOne(), Is.Not.EqualTo(null));
            Assert.That(samplemodel.Posts.FindOne(a => a.title == "Post1"), Is.Not.EqualTo(null));
            //profile search query: db.system.profile.find({ op: 'command', ns : 'tst_abmongodatamodeltest.$cmd', 'command.count': { $exists: true } }).sort({$ts:-1})
            Assert.That(samplemodel.Posts.Any(), Is.Not.EqualTo(null));
            Assert.That(samplemodel.Posts.Any(a => a.title == "Post1"), Is.Not.EqualTo(null));
            _post.title = "Post2";
            //profile search query: db.system.profile.find({ op: 'update', ns : 'tst_abmongodatamodeltest.Posts' }).sort({$ts:-1})
            samplemodel.Posts.Update(_post);
            //profile search query: db.system.profile.find({ op: 'remove', ns : 'tst_abmongodatamodeltest.Posts' }).sort({$ts:-1})
            samplemodel.Posts.Remove(_post);
        }

        [Test]
        public void Test1()
        {
            ClearData();

            Posts _post = null;

            //add post
            _post = new Posts();
            Assert.IsFalse(samplemodel.Posts.CanAdd(_post));

            _post.blogs_id = samplemodel.Blogs.FindOne(a => a.title == "Blog1")._idToString;
            _post.title = "Post1";
            _post.text = "test text 1";
            _post.username = "username";
            _post.email = "username@email.com";

            _post.title = "Post1<";
            Assert.IsFalse(samplemodel.Posts.CanAdd(_post));

            _post.title = "Post1";
            Assert.IsTrue(samplemodel.Posts.CanAdd(_post));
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
            Assert.IsFalse(samplemodel.Blogs.Add(ref errors, ref exceptionTrace, _blog));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(!String.IsNullOrEmpty(exceptionTrace));

            _blog.title = "Blog2";
            Assert.IsTrue(samplemodel.Blogs.Add(ref errors, ref exceptionTrace, _blog));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(String.IsNullOrEmpty(exceptionTrace));

            //edit post1
            _blog = samplemodel.Blogs.FindOne(a => a.title == "Blog1");
            _blog.title = "Blog2";
            Assert.IsFalse(samplemodel.Blogs.Update(ref errors, ref exceptionTrace, _blog));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(!String.IsNullOrEmpty(exceptionTrace));

            _blog = samplemodel.Blogs.FindOne(a => a.title == "Blog1");
            _blog.title = "Blog3";
            Assert.IsTrue(samplemodel.Blogs.Update(ref errors, ref exceptionTrace, _blog));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(String.IsNullOrEmpty(exceptionTrace));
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
            samplemodel.Blogs.Collection.Save(wrongblog);

            Assert.That(samplemodel.Blogs.List().Count, Is.EqualTo(1)); //documents that can not be converted are not listed

            Assert.That(samplemodel.Blogs.List(r => r.title == "Blog1").Count, Is.EqualTo(1));
            Assert.That(samplemodel.Blogs.List(r => r.title == "Blog2w").Count, Is.EqualTo(0));

            Assert.That(samplemodel.Blogs.Find(samplemodel.Blogs.FindOne(r => r.title == "Blog1")._idToString), Is.Not.EqualTo(null));
            Assert.That(samplemodel.Blogs.Find(wrongblog.GetElement("_id").Value.ToString()), Is.EqualTo(null));

            Assert.That(samplemodel.Blogs.List(Query<Blogs>.EQ(o => o._id, samplemodel.Blogs.FindOne(r => r.title == "Blog1")._id)).Count, Is.EqualTo(1));
            Assert.That(samplemodel.Blogs.List(Query<Blogs>.EQ(o => o._id, wrongblog.GetElement("_id").Value)).Count, Is.EqualTo(0));
        }
    }
}
