using System;
using System.Linq;
using NUnit.Framework;
using System.Configuration;
using AB.MongoDataModelSample.Model.Entity;
using System.Collections.Generic;
using MongoDB.Driver.Builders;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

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
            blogs _blog = null;

            foreach (blogs blog in samplemodel.Blogs.List().ToList())
                samplemodel.Blogs.Remove(blog);
            foreach (posts post in samplemodel.Posts.List().ToList())
                samplemodel.Posts.Remove(post);

            IndexKeysBuilder indexKeysBuilder = IndexKeys.Ascending("title");
            IndexOptionsBuilder indexOptionsBuilder = IndexOptions.SetUnique(true).SetDropDups(true);
            samplemodel.Blogs.Collection.CreateIndex(indexKeysBuilder, indexOptionsBuilder);

            _blog = new blogs()
            {
                title = "Blog1",
                description = "test description"
            };
            samplemodel.Blogs.Add(_blog);
        }

        public class fooa1
        {
            [BsonId]
            public string _id { get; set; }
            public string foo { get; set; }
        }

        public class fooa2
        {
            [BsonId]
            public string _id { get; set; }
            public string foo { get; set; }
            public string field2 { get; set; }
        }

        [Test]
        public void Test1()
        {
            ClearData();

            var fooa1 = new fooa1()
            {
                _id = ObjectId.GenerateNewId().ToString(),
                foo = "b"
            };
            samplemodel.Database.GetCollection("unknownschema").Insert(fooa1);

            var fooa2 = new fooa2()
            {
                _id = ObjectId.GenerateNewId().ToString(),
                foo = "b",
                field2 = "field2"

            };
            samplemodel.Database.GetCollection("unknownschema").Insert(fooa2);

            var ax = samplemodel.Database.GetCollection("unknownschema").FindAll();
            var aaa = ax.ToList();

            /*string json = "{ 'foo' : 'bar', 'aaa' : [ 'uno', 'due' ] }";
            BsonDocument document = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<BsonDocument>(json);
            samplemodel.Database.GetCollection("unknownschema").Insert(document);

            string json2 = "{ 'foo' : 'bar', 'asd' : [ 'uno', 'due' ], 'aaaa' : 'asd' }";
            BsonDocument document2 = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<BsonDocument>(json2);
            samplemodel.Database.GetCollection("unknownschema").Insert(document2);

            var query = Query.EQ("foo", "bar");
            IEnumerable<fooa> results = samplemodel.Database.GetCollection("unknownschema").FindAs<fooa>(query).ToList();*/

            posts _post = null;

            //add post
            _post = new posts();
            Assert.IsFalse(samplemodel.Posts.CanAdd(_post));

            _post.blogs_id = samplemodel.Blogs.List(a => a.title == "Blog1").FirstOrDefault()._idToString;
            _post.title = "Post1";
            _post.text = "test text 1";
            _post.username = "username";
            _post.email = "username@email.com";

            _post.title = "Post1<";
            Assert.IsFalse(samplemodel.Posts.CanAdd(_post));

            _post.title = "Post1";
            Assert.IsTrue(samplemodel.Posts.CanAdd(_post));
            samplemodel.Posts.Add(_post);

            Assert.That(samplemodel.Posts.List().Count(), Is.EqualTo(1));

            //edit post1
            _post = samplemodel.Posts.List(a => a.title == "Post1").FirstOrDefault();
            _post.blogs_id = samplemodel.Blogs.List(a => a.title == "Blog1").FirstOrDefault()._idToString;
            _post.title = "Post1";
            _post.text = "test text 2";
            _post.username = "username";
            _post.email = "username@email.com";
            samplemodel.Posts.Update(_post);

            Assert.That(samplemodel.Posts.List(a => a.title == "Post1").FirstOrDefault().text, Is.EqualTo("test text 2"));

            //edit post2
            _post = samplemodel.Posts.List(a => a.title == "Post1").FirstOrDefault();
            _post.blogs_id = samplemodel.Blogs.List(a => a.title == "Blog1").FirstOrDefault()._idToString;
            _post.title = "Post1";
            _post.text = "test text 3";
            _post.username = "username";
            _post.email = "username@email.com";

            Assert.That(samplemodel.Posts.List(a => a.title == "Post1").FirstOrDefault().text, Is.Not.EqualTo("test text 3"));

            samplemodel.Posts.Update(_post);

            Assert.That(samplemodel.Posts.List(a => a.title == "Post1").FirstOrDefault().text, Is.EqualTo("test text 3"));

            samplemodel.Posts.Remove(_post);

            Assert.That(samplemodel.Posts.List(a => a._idToString == _post._idToString).Count, Is.EqualTo(0));
        }

        [Test]
        public void TestExceptionFree1()
        {
            ClearData();

            string[] errors = null;
            string exceptionTrace = null;

            blogs _blog = null;

            //add post
            _blog = new blogs()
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
            _blog = samplemodel.Blogs.List(a => a.title == "Blog1").FirstOrDefault();
            _blog.title = "Blog2";
            Assert.IsFalse(samplemodel.Blogs.Update(ref errors, ref exceptionTrace, _blog));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(!String.IsNullOrEmpty(exceptionTrace));

            _blog = samplemodel.Blogs.List(a => a.title == "Blog1").FirstOrDefault();
            _blog.title = "Blog3";
            Assert.IsTrue(samplemodel.Blogs.Update(ref errors, ref exceptionTrace, _blog));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.IsTrue(String.IsNullOrEmpty(exceptionTrace));
        }
    }
}
