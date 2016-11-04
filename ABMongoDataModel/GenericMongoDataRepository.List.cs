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
                if (LoadAllDocumentsOnSchemaError)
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
                else
                {
                    if (EmitExceptionIfSchemaError)
                        throw;
                    return new List<T>();
                }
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
        /// Get items using a predicate, order items and limit with an offset the selection
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="orderby"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <returns></returns>
        public virtual IList<T> List(Expression<Func<T, bool>> predicate, IGenericMongoOrder<T> orderby, Nullable<int> skip, Nullable<int> take)
        {
            List<T> ret = new List<T>();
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

                    //limits
                    if (skip == null && take == null)
                        ret = dbQueryOrderd.ToList<T>();
                    else if (skip != null && take != null)
                        ret = dbQueryOrderd.Skip((int)skip).Take((int)take).ToList<T>();
                    else if (skip != null && take == null)
                        ret = dbQueryOrderd.Skip((int)skip).ToList<T>();
                    else if (skip == null && take != null)
                        ret = dbQueryOrderd.Take((int)take).ToList<T>();
                }
                else
                {
                    ret = dbQuery.ToList<T>();
                }
            }
            catch
            {
                if (LoadAllDocumentsOnSchemaError)
                {
                    //load all documents as BsonDocument, then deserialize it if possible
                    ret = new List<T>();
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
                else
                {
                    if (EmitExceptionIfSchemaError)
                        throw;
                }
            }
            return ret;
        }

        /// <summary>
        /// Get items using a predicate, order items and limit with an offset the selection, if any exception raised build the exception string
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="orderby"></param>
        /// <param name="skip"></param>
        /// <param name="take"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public IList<T> List(Expression<Func<T, bool>> predicate, IGenericMongoOrder<T> orderby, Nullable<int> skip, Nullable<int> take, ref string exceptionTrace)
        {
            List<T> ret = new List<T>();

            try
            {
                ret = List(predicate, orderby, skip, take).ToList();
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
        /// Get items using a predicate, order items
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="orderby"></param>
        /// <returns></returns>
        public IList<T> List(Expression<Func<T, bool>> predicate, IGenericMongoOrder<T> orderby)
        {
            return List(predicate, orderby, null, null);
        }

        /// <summary>
        /// Get items using a predicate, order items, if any exception raised build the exception string
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="orderby"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public IList<T> List(Expression<Func<T, bool>> predicate, IGenericMongoOrder<T> orderby, ref string exceptionTrace)
        {
            List<T> ret = new List<T>();

            try
            {
                ret = List(predicate, orderby, null, null).ToList();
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
        /// Get all items, order items
        /// </summary>
        /// <param name="orderby"></param>
        /// <returns></returns>
        public IList<T> List(IGenericMongoOrder<T> orderby)
        {
            return List(null, orderby, null, null);
        }

        /// <summary>
        /// Get all items, order items, if any exception raised build the exception string
        /// </summary>
        /// <param name="orderby"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public IList<T> List(IGenericMongoOrder<T> orderby, ref string exceptionTrace)
        {
            List<T> ret = new List<T>();

            try
            {
                ret = List(null, orderby, null, null).ToList();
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
            return List(predicate, null, null, null);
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
                ret = List(predicate, null, null, null).ToList();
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
            return List(null, null, null, null);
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
                ret = List(null, null, null, null).ToList();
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
