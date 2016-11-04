#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace AB.MongoData.Model
{
    public partial class GenericMongoDataRepository<T, M> : IGenericMongoDataRepository<T, M>
        where T : IGenericMongoEntity
        where M : class
    {
        /// <summary>
        /// Get the first or default item using a mongo query
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public T FindOne(IMongoQuery query)
        {
            try
            {
                return Collection.FindOneAs<T>(query);
            }
            catch
            {
                if (LoadAllDocumentsOnSchemaError)
                {
                    //load all documents as BsonDocument, then deserialize it if possible
                    List<T> list = new List<T>();
                    List<BsonDocument> docs = CollectionBson.Find(query).ToList();
                    foreach (BsonDocument doc in docs)
                    {
                        try
                        {
                            list.Add(BsonSerializer.Deserialize<T>(doc));
                        }
                        catch (FormatException) { }
                    }
                    return list.FirstOrDefault();
                }
                else
                {
                    if (EmitExceptionIfSchemaError)
                        throw;
                    return default(T);
                }
            }
        }

        /// <summary>
        /// Get the first or default item using a mongo query, if any exception raised build the exception string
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
        /// Get the first or default item using a predicate, order items
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public T FindOne(Expression<Func<T, bool>> predicate, IGenericMongoOrder<T> orderby)
        {
            T ret = default(T);
            try
            {
                IQueryable<T> dbQuery = null;
                //set the predicate
                if (predicate != null)
                    dbQuery = Collection.AsQueryable<T>().Where(predicate);
                else
                    dbQuery = Collection.AsQueryable<T>();

                if (orderby != null)
                {
                    //build the ordered query
                    IOrderedQueryable<T> dbQueryOrderd = null;
                    foreach (GenericMongoOrder<T> order in GenericMongoOrder<T>.ToArray((GenericMongoOrder<T>)orderby))
                    {
                        if (dbQueryOrderd == null)
                        {
                            if (order.Direction == GenericMongoOrder<T>.Sort.Ascending)
                                dbQueryOrderd = dbQuery.OrderBy(order.Selector);
                            else
                                dbQueryOrderd = dbQuery.OrderByDescending(order.Selector);
                        }
                        else
                        {
                            if (order.Direction == GenericMongoOrder<T>.Sort.Ascending)
                                dbQueryOrderd = dbQueryOrderd.ThenBy(order.Selector);
                            else
                                dbQueryOrderd = dbQueryOrderd.ThenByDescending(order.Selector);
                        }
                    }
                    ret = dbQueryOrderd.Take(1).FirstOrDefault();
                }
                else
                {
                    ret = dbQuery.Take(1).FirstOrDefault();
                }
            }
            catch
            {
                if (LoadAllDocumentsOnSchemaError)
                {
                    //load all documents as BsonDocument, then deserialize it if possible
                    List<T> list = new List<T>();
                    List<BsonDocument> docs = CollectionBson.FindAll().ToList();
                    foreach (BsonDocument doc in docs)
                    {
                        try
                        {
                            list.Add(BsonSerializer.Deserialize<T>(doc));
                        }
                        catch (FormatException) { }
                    }
                    return list.FirstOrDefault();
                }
                else
                {
                    if (EmitExceptionIfSchemaError)
                        throw;
                }
            }
            return ret;
        }

        /// <summary>
        /// Get the first or default item using a predicate, order items, if any exception raised build the exception string
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="orderby"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public T FindOne(Expression<Func<T, bool>> predicate, IGenericMongoOrder<T> orderby, ref string exceptionTrace)
        {
            T ret = default(T);

            try
            {
                ret = FindOne(predicate, orderby);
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
        /// Get the first or default item, order items
        /// </summary>
        /// <param name="orderby"></param>
        /// <returns></returns>
        public T FindOne(IGenericMongoOrder<T> orderby)
        {
            return FindOne(null, orderby);
        }

        /// <summary>
        /// Get the first or default item, order items, if any exception raised build the exception string
        /// </summary>
        /// <param name="orderby"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public T FindOne(IGenericMongoOrder<T> orderby, ref string exceptionTrace)
        {
            T ret = default(T);

            try
            {
                ret = FindOne(null, orderby);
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
        /// Get the first or default item using a predicate
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public T FindOne(Expression<Func<T, bool>> predicate)
        {
            return FindOne(predicate, null);
        }

        /// <summary>
        /// Get the first or default item using a predicate, if any exception raised build the exception string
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
        /// Get the first or default item
        /// </summary>
        /// <returns></returns>
        public T FindOne()
        {
            return Collection.FindOneAs<T>();
        }

        /// <summary>
        /// Get the first or default item, if any exception raised build the exception string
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
    }
}
