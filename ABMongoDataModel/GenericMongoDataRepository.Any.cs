#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Driver;
using System;
using System.Linq.Expressions;

namespace AB.MongoData.Model
{
    public partial class GenericMongoDataRepository<T, M> : IGenericMongoDataRepository<T, M>
        where T : IGenericMongoEntity
        where M : class
    {
        /// <summary>
        /// Check if any item exists using a mongo query
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public bool Any(FilterDefinition<T> query)
        {
            return (Count(query) > 0 ? true : false);
        }

        /// <summary>
        /// Check if any item exists using a mongo query, if any exception raised build the exception string
        /// </summary>
        /// <param name="query"></param>
        /// <param name="exceptionTrace"></param>
        /// <returns></returns>
        public bool Any(FilterDefinition<T> query, ref string exceptionTrace)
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
    }
}
