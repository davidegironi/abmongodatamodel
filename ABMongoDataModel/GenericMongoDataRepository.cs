#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace AB.MongoData.Model
{
    public class GenericMongoDataRepository<T, M> : IGenericMongoDataRepository<T, M>
        where T : IGenericMongoEntity
        where M : class
    {
        /// <summary>
        /// Get or set collection
        /// </summary>
        public MongoCollection<T> Collection { get; private set; }

        /// <summary>
        /// Get or set collection generalized
        /// </summary>
        public MongoCollection<BsonDocument> CollectionBson { get; private set; }

        /// <summary>
        /// Get or set collection name
        /// </summary>
        public string CollectionName { get; private set; }

        /// <summary>
        /// Get or Set caller of this class
        /// </summary>
        protected internal M BaseModel { get; private set; }

        /// <summary>
        /// Exception String Builder max depth
        /// </summary>
        private const int ExceptionStringBuilderMaxDepth = 10;

        /// <summary>
        /// Instantiate the data repository, you must call the Initialize method
        /// </summary>
        public GenericMongoDataRepository()
        { }

        /// <summary>
        /// Instantiate the data repository, you must call the Initialize method
        /// </summary>
        /// <param name="collectionName"></param>
        public GenericMongoDataRepository(string collectionName)
        {
            this.CollectionName = collectionName;
        }

        /// <summary>
        /// Initialize the repository
        /// </summary>
        /// <param name="database"></param>
        /// <param name="baseModel"></param>
        public void Initialize(MongoDatabase database, object baseModel)
        {
            if (String.IsNullOrEmpty(CollectionName))
                CollectionName = typeof(T).Name;
            Collection = database.GetCollection<T>(CollectionName);
            CollectionBson = database.GetCollection<BsonDocument>(CollectionName);
            BaseModel = baseModel as M;
        }

        /// <summary>
        /// Get items using a mongo query
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public IList<T> List(IMongoQuery query)
        {
            try
            {
                return Collection.Find(query).ToList();
            }
            catch
            {
                //load all documents as BsonDocument, then deserialize it if possible
                List<T> ret = new List<T>();
                List<BsonDocument> docs = CollectionBson.Find(query).ToList();
                foreach (BsonDocument doc in docs)
                {
                    try
                    {
                        ret.Add(BsonSerializer.Deserialize<T>(doc));
                    }
                    catch (FormatException) { }
                }
                return ret;
            }

        }

        /// <summary>
        /// Get items using a mongo query, if any exception raised build the exception string
        /// </summary>
        /// <param name="query"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public IList<T> List(IMongoQuery query, ref string exceptionTrace)
        {
            List<T> ret = new List<T>();

            try
            {
                ret = List(query).ToList();
            }
            catch (Exception ex)
            {
                //build string for exception raised during context commit
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Get items using a predicate
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public IList<T> List(Expression<Func<T, bool>> predicate)
        {
            try
            {
                return Collection.AsQueryable<T>().Where(predicate).ToList();
            }
            catch
            {
                //load all documents as BsonDocument
                List<T> ret = List().ToList();
                //apply the predicate
                ret = ret.AsQueryable<T>().Where(predicate).ToList();
                return ret;
            }
        }

        /// <summary>
        /// Get items using a predicate, if any exception raised build the exception string
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public IList<T> List(Expression<Func<T, bool>> predicate, ref string exceptionTrace)
        {
            List<T> ret = new List<T>();

            try
            {
                ret = List(predicate).ToList();
            }
            catch (Exception ex)
            {
                //build string for exception raised during context commit
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Get all items
        /// </summary>
        /// <returns></returns>
        public IList<T> List()
        {
            try
            {
                return Collection.FindAllAs<T>().ToList();
            }
            catch
            {
                //load all documents as BsonDocument, then deserialize it if possible
                List<T> ret = new List<T>();
                List<BsonDocument> docs = CollectionBson.FindAll().ToList();
                foreach (BsonDocument doc in docs)
                {
                    try
                    {
                        ret.Add(BsonSerializer.Deserialize<T>(doc));
                    }
                    catch (FormatException) { }
                }
                return ret;
            }
        }

        /// <summary>
        /// Get all items, if any exception raised build the exception string
        /// </summary>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public IList<T> List(ref string exceptionTrace)
        {
            List<T> ret = new List<T>();

            try
            {
                ret = List().ToList();
            }
            catch (Exception ex)
            {
                //build string for exception raised during context commit
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Find an item by
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_id"></param>
        /// <returns></returns>
        public T Find(string _id)
        {
            try
            {
                return Collection.FindOneByIdAs<T>(new ObjectId(_id));
            }
            catch
            {
                BsonDocument doc = CollectionBson.FindOneById(new ObjectId(_id));
                try
                {
                    return BsonSerializer.Deserialize<T>(doc);
                }
                catch (FormatException) { }

                return default(T);
            }
        }

        /// <summary>
        /// Find an item by, if any exception raised build the exception string
        /// </summary>
        /// <param name="_id"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public T Find(string _id, ref string exceptionTrace)
        {
            try
            {
                return Find(_id);
            }
            catch (Exception ex)
            {
                //build string for exception raised during context commit
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return default(T);
        }

        /// <summary>
        /// Count items using a mongo query
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public long Count(IMongoQuery query)
        {
            return Collection.Count(query);
        }

        /// <summary>
        /// Count items using a mongo query, if any exception raised build the exception string
        /// </summary>
        /// <param name="query"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public long Count(IMongoQuery query, ref string exceptionTrace)
        {
            long ret = 0;

            try
            {
                ret = Count(query);
            }
            catch (Exception ex)
            {
                //build string for exception raised during context commit
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Count items using a predicate
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public long Count(Expression<Func<T, bool>> predicate)
        {
            return Collection.AsQueryable<T>().Where(predicate).Count();
        }

        /// <summary>
        /// Count items using a predicate, if any exception raised build the exception string
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public long Count(Expression<Func<T, bool>> predicate, ref string exceptionTrace)
        {
            long ret = 0;

            try
            {
                ret = Count(predicate);
            }
            catch (Exception ex)
            {
                //build string for exception raised during context commit
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Count all items
        /// </summary>
        /// <returns></returns>
        public long Count()
        {
            return Collection.Count();
        }

        /// <summary>
        /// Count all items, if any exception raised build the exception string
        /// </summary>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public long Count(ref string exceptionTrace)
        {
            long ret = 0;

            try
            {
                ret = Count();
            }
            catch (Exception ex)
            {
                //build string for exception raised during context commit
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Get the FirstOrDefault item using a mongo query
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public T FindOne(IMongoQuery query)
        {
            return Collection.FindOneAs<T>(query);
        }

        /// <summary>
        /// Get the FirstOrDefault item using a mongo query, if any exception raised build the exception string
        /// </summary>
        /// <param name="query"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public T FindOne(IMongoQuery query, ref string exceptionTrace)
        {
            T ret = default(T);

            try
            {
                ret = FindOne(query);
            }
            catch (Exception ex)
            {
                //build string for exception raised during context commit
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Get the FirstOrDefault item using a predicate
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public T FindOne(Expression<Func<T, bool>> predicate)
        {
            //fixme: i produce a COLLSCAN query, insted of a LIMIT QUERY
            return Collection.AsQueryable<T>().FirstOrDefault(predicate);
        }

        /// <summary>
        /// Get the FirstOrDefault item using a predicate, if any exception raised build the exception string
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public T FindOne(Expression<Func<T, bool>> predicate, ref string exceptionTrace)
        {
            T ret = default(T);

            try
            {
                ret = FindOne(predicate);
            }
            catch (Exception ex)
            {
                //build string for exception raised during context commit
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Get the FirstOrDefault item
        /// </summary>
        /// <returns></returns>
        public T FindOne()
        {
            return Collection.FindOneAs<T>();
        }

        /// <summary>
        /// Get FirstOrDefault item, if any exception raised build the exception string
        /// </summary>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public T FindOne(ref string exceptionTrace)
        {
            T ret = default(T);

            try
            {
                ret = FindOne();
            }
            catch (Exception ex)
            {
                //build string for exception raised during context commit
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Check if any item exists using a mongo query
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public bool Any(IMongoQuery query)
        {
            return (Count(query) > 0 ? true : false);
        }

        /// <summary>
        /// Check if any item exists using a mongo query, if any exception raised build the exception string
        /// </summary>
        /// <param name="query"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public bool Any(IMongoQuery query, ref string exceptionTrace)
        {
            return (Count(query, ref exceptionTrace) > 0 ? true : false);
        }

        /// <summary>
        /// Check if any item exists using a predicate
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public bool Any(Expression<Func<T, bool>> predicate)
        {
            return (Count(predicate) > 0 ? true : false);
        }

        /// <summary>
        /// Check if any item exists using a predicate, if any exception raised build the exception string
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public bool Any(Expression<Func<T, bool>> predicate, ref string exceptionTrace)
        {
            return (Count(predicate, ref exceptionTrace) > 0 ? true : false);
        }

        /// <summary>
        /// Check if any item exists 
        /// </summary>
        /// <returns></returns>
        public bool Any()
        {
            return (Count() > 0 ? true : false);
        }

        /// <summary>
        /// Check if any item exists, if any exception raised build the exception string
        /// </summary>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public bool Any(ref string exceptionTrace)
        {
            return (Count(ref exceptionTrace) > 0 ? true : false);
        }

        /// <summary>
        /// Add an item
        /// </summary>
        /// <param name="item"></param>
        public virtual void Add(T item)
        {
            //add item
            item._id = ObjectId.GenerateNewId();
            Collection.Insert<T>(item);
        }

        /// <summary>
        /// Add an item, do check actions, if any exception raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Add(ref string[] errors, ref string exceptionTrace, T item)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if item can be added
                if (CanAdd(ref errors, item))
                {
                    try
                    {
                        //try to add item
                        Add(item);
                        ret = true;
                    }
                    catch (Exception ex)
                    {
                        //build string for exception raised during context commit
                        try
                        {
                            GetExceptionString(ref exceptionTrace, 0, ex);
                        }
                        catch
                        {
                            exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //build string for exception raised during check actions
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Update an item
        /// </summary>
        /// <param name="item"></param>
        public virtual void Update(T item)
        {
            //update item
            IMongoQuery query = Query<T>.EQ(o => o._id, item._id);
            IMongoUpdate update = Update<T>.Replace(item);
            Collection.Update(query, update);
        }

        /// <summary>
        /// Update an item, do check actions, if any exception raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Update(ref string[] errors, ref string exceptionTrace, T item)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if item can be updated
                if (CanUpdate(ref errors, item))
                {
                    try
                    {
                        //try to update item
                        Update(item);
                        ret = true;
                    }
                    catch (Exception ex)
                    {
                        //build string for exception raised during context commit
                        try
                        {
                            GetExceptionString(ref exceptionTrace, 0, ex);
                        }
                        catch
                        {
                            exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //build string for exception raised during check actions
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Remove an item
        /// </summary>
        /// <param name="item"></param>
        public virtual void Remove(T item)
        {
            //remove items
            Collection.Remove(Query<T>.EQ<ObjectId>(p => p._id, item._id));
        }

        /// <summary>
        /// Remove an item, do check actions, if any exception raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Remove(ref string[] errors, ref string exceptionTrace, T item)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if item can be removed
                if (CanRemove(ref errors, item))
                {
                    try
                    {
                        //try to remove item
                        Remove(item);
                        ret = true;
                    }
                    catch (Exception ex)
                    {
                        //build string for exception raised during context commit
                        try
                        {
                            GetExceptionString(ref exceptionTrace, 0, ex);
                        }
                        catch
                        {
                            exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //build string for exception raised during check actions
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Check if an item can be added, return error messages
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public virtual bool CanAdd(ref string[] errors, T item)
        {
            bool ret = true;
            errors = new string[] { };

            return ret;
        }

        /// <summary>
        /// Check if an item can be added
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool CanAdd(T item)
        {
            string[] errors = new string[] { };
            return CanAdd(ref errors, item);
        }

        /// <summary>
        /// Check if an item can be updated, return error messages
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public virtual bool CanUpdate(ref string[] errors, T item)
        {
            bool ret = true;
            errors = new string[] { };

            return ret;
        }

        /// <summary>
        /// Check if an item can be updated
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool CanUpdate(T item)
        {
            string[] errors = new string[] { };
            return CanUpdate(ref errors, item);
        }

        /// <summary>
        /// Check if an item can be removed, return error messages
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="excludedForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public virtual bool CanRemove(bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, T item)
        {
            bool ret = true;
            errors = new string[] { };

            return ret;
        }

        /// <summary>
        /// Check if an item can be removed, do not exclude any foreing key return error messages
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool CanRemove(bool checkForeingKeys, ref string[] errors, T item)
        {
            return CanRemove(checkForeingKeys, null, ref errors, item);
        }

        /// <summary>
        /// Check if an item can be removed, do not exclude any foreing key
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool CanRemove(bool checkForeingKeys, T item)
        {
            string[] errors = new string[] { };
            return CanRemove(checkForeingKeys, ref errors, item);
        }

        /// <summary>
        /// Check if an item can be removed, check foreing keys constraints, do not exclude any foreing key, return error messages
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool CanRemove(ref string[] errors, T item)
        {
            return CanRemove(true, ref errors, item);
        }

        /// <summary>
        /// Check if an item can be removed, check foreing keys constraints, do not exclude any foreing key
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool CanRemove(T item)
        {
            string[] errors = new string[] { };
            return CanRemove(true, ref errors, item);
        }

        /// <summary>
        /// Build the exception string
        /// </summary>
        /// <param name="s"></param>
        /// <param name="depth"></param>
        /// <param name="ex"></param>
        protected void GetExceptionString(ref string s, int depth, Exception ex)
        {
            if (ex == null)
            {
                s += "EXCEPTIONERR   : No Exception found." + Environment.NewLine;
            }
            else
            {
                if (depth < ExceptionStringBuilderMaxDepth)
                {
                    if (depth > 0)
                    {
                        s += "INNEREXCEPTION   " + depth + Environment.NewLine;
                    }
                    s += "MESSAGE        : " + ex.Message + Environment.NewLine;
                    s += "SOURCE         : " + ex.Source + Environment.NewLine;
                    s += "TARGETSITE     : " + ex.TargetSite + Environment.NewLine;
                    s += "STACKTRACE     : " + Environment.NewLine + ex.StackTrace.ToString() + Environment.NewLine;
                    if (ex.InnerException != null)
                    {
                        s += "-------------------------------------------------------" + Environment.NewLine;
                        s += Environment.NewLine;
                        depth++;
                        try
                        {
                            GetExceptionString(ref s, depth, ex.InnerException);
                        }
                        catch
                        {
                            s += "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }
                }
            }
        }
    }
}
