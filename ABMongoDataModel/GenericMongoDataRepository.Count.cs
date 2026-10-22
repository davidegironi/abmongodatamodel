#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace AB.MongoData.Model
{
    public partial class GenericMongoDataRepository<T, M> : IGenericMongoDataRepository<T, M>
        where T : IGenericMongoEntity
        where M : class
    {
        /// <summary>
        /// Count items using a mongo query
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public long Count(FilterDefinition<T> query)
        {
            return Collection.CountDocuments(query);
        }

        /// <summary>
        /// Count items using a mongo query, if any exception raised build the exception string
        /// </summary>
        /// <param name="query"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public long Count(FilterDefinition<T> query, ref string exceptionTrace)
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
            return Collection.AsQueryable<T>().Where(predicate).LongCount<T>();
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
            return Collection.AsQueryable<T>().LongCount<T>();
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
    }
}
